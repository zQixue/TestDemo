using System;
using System.Collections.Generic;
using System.Collections;
using com.buf.battlescriptx;
#if __CSharpLua__
using Union = System.Object;
#endif
namespace BehaviorTree.Game
{
	public class SSDefines
	{

        public const string SS_TP_WINGMANSETPOS = "WingmanSetPos";
        public const string SS_TP_VARGROUP = "VarGroup";
        public const string SS_TP_VARFP = "VarFP";
        public const string SS_TP_VARINT = "VarInt";
        public const string SS_TP_VARFLOAT = "VarFloat";
        public const string SS_TP_VARULONG2INT = "VarUlong2Int";
        public const string SS_TP_VARINT2FP = "VarInt2Fp";
        public const string SS_TP_VARULONGLIST = "VarUlongList";
        public const string SS_TP_VARPOINTLIST = "VarPointList";
        public const string SS_TP_VARFP2INT = "VarFP2Int";
        public const string SS_TP_ULONGLISTADD = "ulongListAdd";
        public const string SS_TP_VARFPLIST = "VarFPList";
        public const string SS_TP_VARBOOL = "VarBool";
        public const string SS_TP_VARSTRING = "VarString";
        public const string SS_TP_ULONGLISTCONTAIN = "ulongListContain";
        public const string SS_TP_VARINTLIST = "VarIntList";
        public const string SS_TP_VARFIXVECTOR2 = "VarFixVector2";
        public const string SS_TP_ULONGLISTREMOVE = "ulongListRemove";
        public const string SS_TP_MAPAREA = "MapArea";
        public const string SS_TP_FRAMEWAITING = "FrameWaiting";
        public const string SS_TP_ENTRY = "Entry";
        public const string SS_TP_STOPWAITING = "StopWaiting";
        public const string SS_TP_MODULE = "Module";
        public const string SS_TP_SCRIPTCONTROLLER = "ScriptController";
        public const string SS_TP_SWITCH = "Switch";
        public const string SS_TP_MULTIWAITING = "MultiWaiting";
        public const string SS_TP_WAITINGMULTITOONE = "WaitingMultiToOne";
        public const string SS_TP_END = "End";
        public const string SS_TP_WAITING = "Waiting";
        public const string SS_TP_FLOAT = "Float";
        public const string SS_TP_BLOCKER = "Blocker";
        public const string SS_TP_MULTIKEY = "MultiKey";
        public const string SS_TP_SUBSCRIPT = "SubScript";
        public const string SS_TP_FRAMETICK = "FrameTick";
        public const string SS_TP_STOPFRAMEWAITING = "StopFrameWaiting";
        public const string SS_TP_MULTITOONE = "MultiToOne";
        public const string SS_TP_MODIFYBULLETDAMAGEATTENUATION = "ModifyBulletDamageAttenuation";
        public const string SS_TP_COMBINESTRING = "CombineString";
        public const string SS_TP_ENTITYPOSITIONDETECT = "EntityPositionDetect";
        public const string SS_TP_GETENTITYLAYER = "GetEntityLayer";
        public const string SS_TP_ENTITYSETPOSITION = "EntitySetPosition";
        public const string SS_TP_GETENTITYID = "GetEntityID";
        public const string SS_TP_GETENTITYPOS = "GetEntityPos";
        public const string SS_TP_CHECKENTITYDEAD = "CheckEntityDead";
        public const string SS_TP_PETGENERATEFLAMECOLLIDERBOX = "PetGenerateFlameColliderBox";
        public const string SS_TP_MONSTERLINKCHECK = "MonsterLinkCheck";
        public const string SS_TP_SURROUNDMONSTERS = "SurroundMonsters";
        public const string SS_TP_MONSTERSPINEUVCONTROLLER = "MonsterSpineUVController";
        public const string SS_TP_SKILLFINISH = "SkillFinish";
        public const string SS_TP_BTCONDITION = "BTCondition";
        public const string SS_TP_BTPARALLEL = "BTParallel";
        public const string SS_TP_BTWAIT = "BTWait";
        public const string SS_TP_NOT = "Not";
        public const string SS_TP_FUNCCONDITION = "FuncCondition";
        public const string SS_TP_BEHAVICBASE = "BehavicBase";
        public const string SS_TP_PARAMCONDITION = "ParamCondition";
        public const string SS_TP_AND = "And";
        public const string SS_TP_BTWITHDECORATION = "BTWithDecoration";
        public const string SS_TP_BTAGENTFUNC = "BTAgentFunc";
        public const string SS_TP_ACTIONBASE = "ActionBase";
        public const string SS_TP_AIROOT = "AIRoot";
        public const string SS_TP_OR = "Or";
        public const string SS_TP_BTSEQUENCE = "BTSequence";
        public const string SS_TP_BTFORCESUCCESS = "BTForceSuccess";
        public const string SS_TP_ACTIONHOLDER = "ActionHolder";
        public const string SS_TP_CONDITION = "Condition";
        public const string SS_TP_BTSELECTOR = "BTSelector";
        public const string SS_TP_CLEARWEAPONHITCOUNT = "ClearWeaponHitCount";
        public const string SS_TP_PLAYERCOLLISIONBULLETREFLECTION = "PlayerCollisionBulletReflection";
        public const string SS_TP_WAITBULLETFIRSTCOLLISIONEVENT = "WaitBulletFirstCollisionEvent";
        public const string SS_TP_EQUAL = "Equal";
        public const string SS_TP_UNIONCALC = "UnionCalc";
        public const string SS_TP_COMPARE = "Compare";
        public const string SS_TP_MODULO = "Modulo";
        public const string SS_TP_LESSOREQUAL = "LessOrEqual";
        public const string SS_TP_COMPAREINT = "CompareInt";
        public const string SS_TP_GREATER = "Greater";
        public const string SS_TP_SUBTRACTION = "Subtraction";
        public const string SS_TP_GREATEROREQUAL = "GreaterOrEqual";
        public const string SS_TP_SUBTRACTIONINT = "SubtractionInt";
        public const string SS_TP_ADD = "Add";
        public const string SS_TP_LESS = "Less";
        public const string SS_TP_DIVIDE = "Divide";
        public const string SS_TP_MULT = "Mult";
        public const string SS_TP_BLACKBOARDSTRING = "BlackBoardString";
        public const string SS_TP_LOOP = "Loop";
        public const string SS_TP_LOOPONLYNEXT = "LoopOnlyNext";
        public const string SS_TP_INFINITELOOP = "InfiniteLoop";

        public enum SS_TYPE_ID
        {
            _WingmanSetPos = 790748943,
            _VarGroup = 245545184,
            _VarFP = 286024579,
            _VarInt = 573584682,
            _VarFloat = 366949999,
            _VarUlong2Int = 381991572,
            _VarInt2Fp = 1025460816,
            _VarUlongList = 323423305,
            _VarPointList = 936377598,
            _VarFP2Int = 981740800,
            _ulongListAdd = 888045954,
            _VarFPList = 1023552254,
            _VarBool = 1057066110,
            _VarString = 1007495636,
            _ulongListContain = 150346749,
            _VarIntList = 90921239,
            _VarFixVector2 = 9011103,
            _ulongListRemove = 89430190,
            _MapArea = 472493761,
            _FrameWaiting = 511796329,
            _Entry = 834831764,
            _StopWaiting = 688661388,
            _Module = 888941447,
            _ScriptController = 864869498,
            _Switch = 405185464,
            _MultiWaiting = 656383413,
            _WaitingMultiToOne = 295001689,
            _End = 263245418,
            _Waiting = 519659095,
            _Float = 1055498866,
            _Blocker = 888685212,
            _MultiKey = 342446539,
            _SubScript = 437782293,
            _FrameTick = 805871042,
            _StopFrameWaiting = 968801835,
            _MultiToOne = 942880900,
            _ModifyBulletDamageAttenuation = 625510284,
            _CombineString = 492063333,
            _EntityPositionDetect = 904683116,
            _GetEntityLayer = 590403478,
            _EntitySetPosition = 186373287,
            _GetEntityID = 1038399943,
            _GetEntityPos = 77280866,
            _CheckEntityDead = 16178468,
            _PetGenerateFlameColliderBox = 622558666,
            _MonsterLinkCheck = 955170950,
            _SurroundMonsters = 920517880,
            _MonsterSpineUVController = 11694840,
            _SkillFinish = 671744802,
            _BTCondition = 188909856,
            _BTParallel = 1018373847,
            _BTWait = 440810509,
            _Not = 588818879,
            _FuncCondition = 419653167,
            _BehavicBase = 37038466,
            _ParamCondition = 714704026,
            _And = 85347451,
            _BTWithDecoration = 764698371,
            _BTAgentFunc = 1037958671,
            _ActionBase = 133822071,
            _AIRoot = 1061494527,
            _Or = 793919671,
            _BTSequence = 449444091,
            _BTForceSuccess = 212202712,
            _ActionHolder = 896193446,
            _Condition = 359418202,
            _BTSelector = 835346697,
            _ClearWeaponHitCount = 402182915,
            _PlayerCollisionBulletReflection = 365266733,
            _WaitBulletFirstCollisionEvent = 952448841,
            _Equal = 561881673,
            _UnionCalc = 940161263,
            _Compare = 822721772,
            _Modulo = 1062004885,
            _LessOrEqual = 454827880,
            _CompareInt = 475153333,
            _Greater = 655583423,
            _Subtraction = 515813394,
            _GreaterOrEqual = 175323930,
            _SubtractionInt = 721536589,
            _Add = 864796424,
            _Less = 365061586,
            _Divide = 584266160,
            _Mult = 715638016,
            _BlackBoardString = 52004027,
            _Loop = 833721390,
            _LoopOnlyNext = 964841787,
            _InfiniteLoop = 749181613,
        }

        public static Dictionary<int, StateScriptNodeStaticInfo> SSNodeStaticInfo = new Dictionary<int, StateScriptNodeStaticInfo>
        {
            { 790748943 , new StateScriptNodeStaticInfo{ name = "WingmanSetPos" } },
            { 245545184 , new StateScriptNodeStaticInfo{ name = "VarGroup" } },
            { 286024579 , new StateScriptNodeStaticInfo{ name = "VarFP" } },
            { 573584682 , new StateScriptNodeStaticInfo{ name = "VarInt" } },
            { 366949999 , new StateScriptNodeStaticInfo{ name = "VarFloat" } },
            { 381991572 , new StateScriptNodeStaticInfo{ name = "VarUlong2Int" } },
            { 1025460816 , new StateScriptNodeStaticInfo{ name = "VarInt2Fp" } },
            { 323423305 , new StateScriptNodeStaticInfo{ name = "VarUlongList" } },
            { 936377598 , new StateScriptNodeStaticInfo{ name = "VarPointList" } },
            { 981740800 , new StateScriptNodeStaticInfo{ name = "VarFP2Int" } },
            { 888045954 , new StateScriptNodeStaticInfo{ name = "ulongListAdd" } },
            { 1023552254 , new StateScriptNodeStaticInfo{ name = "VarFPList" } },
            { 1057066110 , new StateScriptNodeStaticInfo{ name = "VarBool" } },
            { 1007495636 , new StateScriptNodeStaticInfo{ name = "VarString" } },
            { 150346749 , new StateScriptNodeStaticInfo{ name = "ulongListContain" } },
            { 90921239 , new StateScriptNodeStaticInfo{ name = "VarIntList" } },
            { 9011103 , new StateScriptNodeStaticInfo{ name = "VarFixVector2" } },
            { 89430190 , new StateScriptNodeStaticInfo{ name = "ulongListRemove" } },
            { 472493761 , new StateScriptNodeStaticInfo{ name = "MapArea" } },
            { 511796329 , new StateScriptNodeStaticInfo{ name = "FrameWaiting" } },
            { 834831764 , new StateScriptNodeStaticInfo{ name = "Entry" } },
            { 688661388 , new StateScriptNodeStaticInfo{ name = "StopWaiting" } },
            { 888941447 , new StateScriptNodeStaticInfo{ name = "Module" } },
            { 864869498 , new StateScriptNodeStaticInfo{ name = "ScriptController" } },
            { 405185464 , new StateScriptNodeStaticInfo{ name = "Switch" } },
            { 656383413 , new StateScriptNodeStaticInfo{ name = "MultiWaiting" } },
            { 295001689 , new StateScriptNodeStaticInfo{ name = "WaitingMultiToOne" } },
            { 263245418 , new StateScriptNodeStaticInfo{ name = "End" } },
            { 519659095 , new StateScriptNodeStaticInfo{ name = "Waiting" } },
            { 1055498866 , new StateScriptNodeStaticInfo{ name = "Float" } },
            { 888685212 , new StateScriptNodeStaticInfo{ name = "Blocker" } },
            { 342446539 , new StateScriptNodeStaticInfo{ name = "MultiKey" } },
            { 437782293 , new StateScriptNodeStaticInfo{ name = "SubScript" } },
            { 805871042 , new StateScriptNodeStaticInfo{ name = "FrameTick" } },
            { 968801835 , new StateScriptNodeStaticInfo{ name = "StopFrameWaiting" } },
            { 942880900 , new StateScriptNodeStaticInfo{ name = "MultiToOne" } },
            { 625510284 , new StateScriptNodeStaticInfo{ name = "ModifyBulletDamageAttenuation" } },
            { 492063333 , new StateScriptNodeStaticInfo{ name = "CombineString" } },
            { 904683116 , new StateScriptNodeStaticInfo{ name = "EntityPositionDetect" } },
            { 590403478 , new StateScriptNodeStaticInfo{ name = "GetEntityLayer" } },
            { 186373287 , new StateScriptNodeStaticInfo{ name = "EntitySetPosition" } },
            { 1038399943 , new StateScriptNodeStaticInfo{ name = "GetEntityID" } },
            { 77280866 , new StateScriptNodeStaticInfo{ name = "GetEntityPos" } },
            { 16178468 , new StateScriptNodeStaticInfo{ name = "CheckEntityDead" } },
            { 622558666 , new StateScriptNodeStaticInfo{ name = "PetGenerateFlameColliderBox" } },
            { 955170950 , new StateScriptNodeStaticInfo{ name = "MonsterLinkCheck" } },
            { 920517880 , new StateScriptNodeStaticInfo{ name = "SurroundMonsters" } },
            { 11694840 , new StateScriptNodeStaticInfo{ name = "MonsterSpineUVController" } },
            { 671744802 , new StateScriptNodeStaticInfo{ name = "SkillFinish" } },
            { 188909856 , new StateScriptNodeStaticInfo{ name = "BTCondition" } },
            { 1018373847 , new StateScriptNodeStaticInfo{ name = "BTParallel" } },
            { 440810509 , new StateScriptNodeStaticInfo{ name = "BTWait" } },
            { 588818879 , new StateScriptNodeStaticInfo{ name = "Not" } },
            { 419653167 , new StateScriptNodeStaticInfo{ name = "FuncCondition" } },
            { 37038466 , new StateScriptNodeStaticInfo{ name = "BehavicBase" } },
            { 714704026 , new StateScriptNodeStaticInfo{ name = "ParamCondition" } },
            { 85347451 , new StateScriptNodeStaticInfo{ name = "And" } },
            { 764698371 , new StateScriptNodeStaticInfo{ name = "BTWithDecoration" } },
            { 1037958671 , new StateScriptNodeStaticInfo{ name = "BTAgentFunc" } },
            { 133822071 , new StateScriptNodeStaticInfo{ name = "ActionBase" } },
            { 1061494527 , new StateScriptNodeStaticInfo{ name = "AIRoot" } },
            { 793919671 , new StateScriptNodeStaticInfo{ name = "Or" } },
            { 449444091 , new StateScriptNodeStaticInfo{ name = "BTSequence" } },
            { 212202712 , new StateScriptNodeStaticInfo{ name = "BTForceSuccess" } },
            { 896193446 , new StateScriptNodeStaticInfo{ name = "ActionHolder" } },
            { 359418202 , new StateScriptNodeStaticInfo{ name = "Condition" } },
            { 835346697 , new StateScriptNodeStaticInfo{ name = "BTSelector" } },
            { 402182915 , new StateScriptNodeStaticInfo{ name = "ClearWeaponHitCount" } },
            { 365266733 , new StateScriptNodeStaticInfo{ name = "PlayerCollisionBulletReflection" } },
            { 952448841 , new StateScriptNodeStaticInfo{ name = "WaitBulletFirstCollisionEvent" } },
            { 561881673 , new StateScriptNodeStaticInfo{ name = "Equal" } },
            { 940161263 , new StateScriptNodeStaticInfo{ name = "UnionCalc" } },
            { 822721772 , new StateScriptNodeStaticInfo{ name = "Compare" } },
            { 1062004885 , new StateScriptNodeStaticInfo{ name = "Modulo" } },
            { 454827880 , new StateScriptNodeStaticInfo{ name = "LessOrEqual" } },
            { 475153333 , new StateScriptNodeStaticInfo{ name = "CompareInt" } },
            { 655583423 , new StateScriptNodeStaticInfo{ name = "Greater" } },
            { 515813394 , new StateScriptNodeStaticInfo{ name = "Subtraction" } },
            { 175323930 , new StateScriptNodeStaticInfo{ name = "GreaterOrEqual" } },
            { 721536589 , new StateScriptNodeStaticInfo{ name = "SubtractionInt" } },
            { 864796424 , new StateScriptNodeStaticInfo{ name = "Add" } },
            { 365061586 , new StateScriptNodeStaticInfo{ name = "Less" } },
            { 584266160 , new StateScriptNodeStaticInfo{ name = "Divide" } },
            { 715638016 , new StateScriptNodeStaticInfo{ name = "Mult" } },
            { 52004027 , new StateScriptNodeStaticInfo{ name = "BlackBoardString" } },
            { 833721390 , new StateScriptNodeStaticInfo{ name = "Loop" } },
            { 964841787 , new StateScriptNodeStaticInfo{ name = "LoopOnlyNext" } },
            { 749181613 , new StateScriptNodeStaticInfo{ name = "InfiniteLoop" } },
        };

        public static Dictionary<int, string> AgentId2Name = new Dictionary<int, string>
        {
        };

        public static Dictionary<int, Union> BlackBoardVarId2Defaults = new Dictionary<int, Union>
        {
        };
	}

    public enum AgentVarIds
    {
    }

    public enum AgentMapVarIds
    {
    }

    public enum ScriptHashIds
    {
        ID_TESTBOOM = 525340710,
        ID_TESTATTACK = 715079468,
        ID_TESTJIAOXUE = 31887632,
        ID_SEASONCOMMON = 492801656,
        ID_TESTBIGBOOM = 975262104,
        ID_TESTBIRD = 160170369,
        ID_TESTRUNE = 271156300,
        ID_STORYTALK = 540228764,
        ID_ = 87470245,
        ID_TESTMODULE = 40773773,
        ID_TESTPASSIVEWEAPONMONSTER = 858216538,
        ID_COUNTERITEM = 688489798,
        ID_TESTROUGE = 166001838,
    }

    public enum ScriptVarIds
    {
    }

    public enum ScriptIds
    {
        ID_TESTBOOM = 525340710,
        ID_TESTATTACK = 715079468,
        ID_TESTJIAOXUE = 31887632,
        ID_SEASONCOMMON = 492801656,
        ID_TESTBIGBOOM = 975262104,
        ID_TESTBIRD = 160170369,
        ID_TESTRUNE = 271156300,
        ID_STORYTALK = 540228764,
        ID_ = 87470245,
        ID_TESTMODULE = 40773773,
        ID_TESTPASSIVEWEAPONMONSTER = 858216538,
        ID_COUNTERITEM = 688489798,
        ID_TESTROUGE = 166001838,
    }

    public enum AgentIds
    {
    }

}
namespace BehaviorTree.Enum
{
    public enum DashType
    {
        ToTarget = 0,
        ByDirection = 1,
    }
    public enum EntityType
    {
        None = 0,
        Player = 1,
        Monster = 2,
        Bullet = 3,
        Weapon = 4,
        Rune = 5,
        Trap = 6,
        Effect = 7,
        DropItem = 8,
        Wingman = 9,
        Pet = 10,
    }
    public enum ColliderType
    {
        Box = 0,
        Circle = 1,
    }
    public enum Direction
    {
        Up = 0,
        Down = 1,
        Left = 2,
        Right = 3,
        Center = 4,
    }
    public enum CalcType
    {
        Add = 0,
        Sub = 1,
        Mul = 2,
        Div = 3,
    }
    public enum BulletHomingType
    {
        Line = 0,
        TargetOnce = 1,
        TargetUpdate = 2,
        MoveAlong = 3,
        BoundNormal = 4,
        SourceTrackingUpdate = 5,
        TargetDifferentEnemy = 6,
        SourceTrackingUpdateNoDead = 7,
        TargetOnceBoss = 8,
        TargetUpdateBoss = 9,
    }
    public enum MoveEndType
    {
        OutOfScreen = 0,
        OutOfScreenNoReset = 7,
        TouchBound = 1,
        PathEnd = 2,
        TouchAllBound = 3,
        TimeOut = 4,
        TouchAllBoundRebound = 5,
        TimeOutForce = 6,
        UniformMotionToTarget = 8,
        AccMotionToTarget = 9,
        AccMotionToTargetWithSpeed = 10,
        TimeOutNoCollision = 11,
    }
    public enum CollisionLayer
    {
        Cat1 = 1,
        Cat2 = 2,
        Cat3 = 4,
        Cat4 = 8,
        Cat5 = 16,
        Cat6 = 32,
        Cat7 = 64,
    }
    public enum BulletParam
    {
        SpeedRatio = 0,
        MaxLockRotationSpeed = 1,
        PenetrateAttackInterval = 2,
        RotatingBallCdTime = 3,
        DamageAttenuation = 4,
        PenetrateTimes = 5,
        MaxAttenuationTimes = 6,
        MaxHitTimes = 7,
        Speed = 8,
        LifeTime = 9,
        Rotate = 10,
        PenetrateResetable = 11,
        RotationSpeedRatio = 12,
        LifeTimeAddition = 13,
        PenetrateBaseRatio = 14,
        BulletLayer = 15,
        acceSpeed = 16,
    }
    public enum WeaponType
    {
        Main = 0,
        CounterAttack = 1,
        UltimateSkill = 2,
        Buff = 3,
        Item = 4,
        Support = 5,
        Passive = 6,
        RandomSet = 7,
    }
    public enum GuideDialogEnterDirection
    {
        Left = 0,
        Right = 1,
    }
    public enum GuideFingerAnimation
    {
        Click_rightup = 2,
        Click_rightdown = 3,
        Click_leftup = 4,
        Click_leftdown = 5,
    }
    public enum GuideEnum
    {
        Guide1 = 0,
        Guide2 = 1,
    }
    public enum TestEnum
    {
        None = 0,
        Enum1 = 1,
        Enum2 = 2,
    }
}