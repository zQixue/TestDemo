using System;
using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    public Transform player;
    public float smoothing = 3.0f;

    [Header("Look Offset")]
    [Tooltip("Higher value makes the camera look upward; lower/negative value makes it look downward.")]
    public float lookHeightOffset = 1.0f;

    private Vector3 offset;

    private void Start()
    {
        offset = transform.position - player.position;
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition = player.position + player.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothing);

        Vector3 lookTarget = player.position + Vector3.up * lookHeightOffset;
        transform.LookAt(lookTarget);
    }
    
}