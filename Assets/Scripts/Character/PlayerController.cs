using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
[DefaultExecutionOrder(500)]
public class PlayerController : MonoBehaviour
{
    [Header("移动参数")]
    [SerializeField] private float walkSpeed = 2.5f;
    [SerializeField] private float runSpeed = 5.5f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -25.0f;
    [SerializeField] private float speedSmoothTime = 0.10f;
    [SerializeField] private float rotationSmoothTime = 0.10f;

    [Header("动画混合时间")]
    [SerializeField] private float animationBlendTime = 0.15f;

    [Header("摄像机")]
    [SerializeField] private Camera movementCamera;

    [Header("CharacterController 贴合模型")]
    [SerializeField] private bool fitControllerToModel = true;
    [Tooltip("胶囊高度（模型本地空间单位，会随 Transform 缩放）")]
    [SerializeField] private float controllerHeight = 1.25f;
    [Tooltip("胶囊半径（模型本地空间单位，会随 Transform 缩放）")]
    [SerializeField] private float controllerRadius = 0.25f;
    [Tooltip("皮肤厚度（模型本地空间单位）")]
    [SerializeField] private float controllerSkinWidth = 0.025f;

    private CharacterController characterController;
    private Animator animator;
    private Camera currentCamera;
    private Transform cachedTransform;

    private Vector2 input;
    private Vector3 velocity;
    private Vector3 currentMovementDirection;
    private float currentHorizontalSpeed;
    private float currentRotationVelocity;
    private float horizontalSpeedVelocity;

    private bool isGrounded;
    private bool isJumping;
    private bool isAttacking;
    private int currentAttackState;
    private KeyCode currentAttackKey = KeyCode.None;

    private static readonly int StandState = Animator.StringToHash("stand");
    private static readonly int MoveState = Animator.StringToHash("move");
    private static readonly int JumpState = Animator.StringToHash("jump");
    private static readonly int Jump1State = Animator.StringToHash("jump1");
    private static readonly int Jump2State = Animator.StringToHash("jump2");
    private static readonly int Attack1State = Animator.StringToHash("attack1");
    private static readonly int Attack2State = Animator.StringToHash("attack2");
    private static readonly int Attack4State = Animator.StringToHash("attack4");


    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        cachedTransform = transform;

        // CharacterController controls displacement, so root motion must not fight with it.
        animator.applyRootMotion = false;

        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogError($"{name} 没有设置 AnimatorController。");
            enabled = false;
        }

        FitCharacterControllerToModel();
    }

    // 角色模型的根节点缩放为 2.5，CharacterController 的胶囊尺寸会随 Transform 缩放。
    // 原组件 center=(0,0,0)、height=2、radius=0.5：胶囊以模型脚底原点为中心，下半部分伸到地形以下，
    // 与 RCCTerrain 的 TerrainCollider 解算穿透时会把角色顶起约 2.14 单位（地形 3.003 -> 根节点 5.140），
    // 模型脚底在根节点 y=0 处，因此看起来悬空。
    // 这里把胶囊底部对齐到模型脚底（本地 y=0），并按模型本地尺寸重设高度、半径和皮肤厚度，
    // 使角色落到地形表面（实测根节点 y 与 RCCTerrain 高度一致）。
    private void FitCharacterControllerToModel()
    {
        if (!fitControllerToModel)
            return;

        float height = Mathf.Max(controllerHeight, controllerRadius * 2.0f);
        characterController.height = height;
        characterController.radius = controllerRadius;
        characterController.center = new Vector3(0.0f, height * 0.5f, 0.0f);
        characterController.skinWidth = Mathf.Min(controllerSkinWidth, controllerRadius * 0.5f);
    }

    private void Update()
    {
        ReadInput();
        UpdateGroundAndJump();
        UpdateAttackInput();
        UpdateMovement();
        UpdateAnimation();
    }

    private void ReadInput()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        input = Vector2.ClampMagnitude(input, 1.0f);
    }

    private void UpdateGroundAndJump()
    {
        isGrounded = characterController.isGrounded;

        if (isGrounded && velocity.y < 0.0f)
            velocity.y = -2.0f;

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isJumping && !isAttacking)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2.0f * gravity);
            isJumping = true;

            // 快速移动（跑起来了）时起跳播放 jump2；原地/慢速起跳播放默认 jump。
            int jumpState = IsFastMoving() ? Jump2State : JumpState;
            animator.CrossFadeInFixedTime(jumpState, animationBlendTime, 0, 0.0f);
        }
    }

    private bool IsFastMoving()
    {
        bool hasMoveInput = input.sqrMagnitude > 0.01f;
        bool isRunningKey = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        float fastSpeedThreshold = (walkSpeed + runSpeed) * 0.5f;
        return hasMoveInput && (isRunningKey || currentHorizontalSpeed >= fastSpeedThreshold);
    }

    private void UpdateMovement()
    {
        Vector3 inputDirection = GetCameraRelativeInputDirection();
        bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        float targetSpeed = input.sqrMagnitude > 0.01f
            ? (isRunning ? runSpeed : walkSpeed)
            : 0.0f;

        // attack1/attack2/attack4 是原地释放的技能动作，攻击期间如果仍按行走速度位移，
        // 脚底与地面不同步就会像“被拖着走”。攻击时把目标速度置 0，
        // 由下面的 SmoothDamp 平滑减速/恢复，做到边跑边放技能时丝滑停住再平滑接回移动。
        if (isAttacking)
            targetSpeed = 0.0f;

        currentHorizontalSpeed = Mathf.SmoothDamp(
            currentHorizontalSpeed,
            targetSpeed,
            ref horizontalSpeedVelocity,
            speedSmoothTime);
        currentHorizontalSpeed = Mathf.Max(0.0f, currentHorizontalSpeed);

        if (input.sqrMagnitude > 0.01f)
        {
            currentMovementDirection = inputDirection;
            float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg;
            float smoothRotation = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetAngle,
                ref currentRotationVelocity,
                rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0.0f, smoothRotation, 0.0f);
        }

        // 之前只在落地时把 velocity.y 设为 -2，从未按 gravity 累积速度：
        // 角色初始 Y 偏高（运行中为 3.138，实际贴地高度为 2.6 左右）或离开地面后不会下落，导致模型一直悬空。
        if (!isGrounded)
            velocity.y += gravity * Time.deltaTime;

        Vector3 movement = currentMovementDirection * currentHorizontalSpeed;
        movement += Vector3.up * velocity.y;
        characterController.Move(movement * Time.deltaTime);

        isGrounded = characterController.isGrounded;

        if (isGrounded && isJumping && velocity.y <= 0.0f)
            isJumping = false;
    }

    private void UpdateAttackInput()
    {
        if (isJumping || isAttacking)
            return;

        KeyCode attackKey = KeyCode.None;
        int attackState = 0;
        if (Input.GetKeyDown(KeyCode.J))
        {
            attackKey = KeyCode.J;
            attackState = Attack1State;   // 技能1：attack1
        }
        else if (Input.GetKeyDown(KeyCode.K))
        {
            attackKey = KeyCode.K;
            attackState = Attack2State;   // 技能2：attack2
        }
        else if (Input.GetKeyDown(KeyCode.L))
        {
            attackKey = KeyCode.L;
            attackState = Attack4State;   // 技能3：attack4
        }

        if (attackState == 0)
            return;

        isAttacking = true;
        currentAttackState = attackState;
        currentAttackKey = attackKey;
        animator.CrossFadeInFixedTime(attackState, animationBlendTime, 0, 0.0f);
    }

    private Vector3 GetCameraRelativeInputDirection()
    {
        if (input.sqrMagnitude < 0.01f)
            return Vector3.zero;

        Camera referenceCamera = movementCamera != null
            ? movementCamera
            : Camera.main;
        Transform referenceTransform = referenceCamera != null
            ? referenceCamera.transform
            : cachedTransform;

        Vector3 forward = referenceTransform.forward;
        forward.y = 0.0f;
        forward.Normalize();

        Vector3 right = referenceTransform.right;
        right.y = 0.0f;
        right.Normalize();

        // W = forward, S = backward, A = left, D = right.
        Vector3 direction = forward * input.y + right * input.x;
        direction.y = 0.0f;
        direction.Normalize();
        return direction;
    }

    private void UpdateAnimation()
    {
        AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);

        // 攻击（attack1 / attack2 / attack4）：按一次播一次；
        // 动画播完时若按键仍按住则从头再次播放（循环），已松手则回到默认 stand/move 动画。
        if (isAttacking)
        {
            bool isTransitioning = animator.IsInTransition(0);
            bool inAttackState = currentState.shortNameHash == currentAttackState;
            bool enteringAttack = isTransitioning &&
                                  animator.GetNextAnimatorStateInfo(0).shortNameHash == currentAttackState;

            // 正在切入攻击动画，等待过渡完成
            if (enteringAttack)
                return;

            // AnimatorController 里 attack1/attack2/attack4 等状态配置了自动过渡到 ready（HasExitTime，ExitTime≈0.8），
            // 播到 ExitTime 时控制器会自己切到 ready，永远等不到 normalizedTime >= 1；
            // 因此只要不在攻击状态，或正在过渡离开攻击状态，就视为攻击播放结束。
            bool attackFinished;
            if (isTransitioning)
            {
                attackFinished = !inAttackState ||
                                 animator.GetNextAnimatorStateInfo(0).shortNameHash != currentAttackState;
            }
            else
            {
                attackFinished = !inAttackState || currentState.normalizedTime >= 1.0f;
            }

            if (!attackFinished)
                return;

            if (currentAttackKey != KeyCode.None && Input.GetKey(currentAttackKey))
            {
                // 持续按住：从头重新播放当前攻击动画
                animator.Play(currentAttackState, 0, 0.0f);
            }
            else
            {
                // 已松手：结束攻击，回到默认 stand（有移动输入时为 move）动画
                isAttacking = false;
                currentAttackState = 0;
                currentAttackKey = KeyCode.None;
                CrossFadeToLocomotion(true);
            }
            return;
        }

        bool isJumpState = currentState.shortNameHash == JumpState ||
                           currentState.shortNameHash == Jump1State ||
                           currentState.shortNameHash == Jump2State;

        // The P1 controller has no configured transitions, so the script returns
        // from one-shot jump states after landing or after the animation ends.
        if (isJumping && isJumpState &&
            (isGrounded || currentState.normalizedTime >= 1.0f))
        {
            isJumping = false;
            CrossFadeToLocomotion(true);
            return;
        }

        if (isJumping && isJumpState)
            return;

        CrossFadeToLocomotion();
    }

    private void CrossFadeToLocomotion(bool forceRestart = false)
    {
        bool isMoving = input.sqrMagnitude > 0.01f;
        int targetState = isMoving ? MoveState : StandState;

        AnimatorStateInfo currentState = animator.GetCurrentAnimatorStateInfo(0);
        bool isTransitioning = animator.IsInTransition(0);

        if (!forceRestart)
        {
            if (isTransitioning)
            {
                // 正在过渡到目标状态时不要再触发 CrossFade，否则会把归一化时间重置为 0，动画会卡在第一帧。
                AnimatorStateInfo nextState = animator.GetNextAnimatorStateInfo(0);
                if (nextState.shortNameHash == targetState)
                    return;
            }
            else if (currentState.shortNameHash == targetState)
            {
                // move 若为非循环动画，播放结束后 normalizedTime 停在 1；仍按住移动键则从头重播，形成循环。
                if (isMoving && !currentState.loop && currentState.normalizedTime >= 1.0f)
                    animator.CrossFadeInFixedTime(targetState, animationBlendTime, 0, 0.0f);
                return;
            }
        }

        animator.CrossFadeInFixedTime(targetState, animationBlendTime, 0, 0.0f);
    }
}