using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
#if __CSharpLua__
using Union = System.Object;
#endif
namespace com.buf.battlescriptx
{
    public class OVMDefines
    {
        //操作码
        public const UInt16 OP_ASSIGN_BAVAR = 100;
        public const UInt16 OP_PUSH_BAVAR = 200;
        public const UInt16 OP_CALL_FUNC = 300;
        public const UInt16 OP_PUSH_FUNCID = 400;
        public const UInt16 OP_ADD = 1000;
        public const UInt16 OP_SUB = 1100;
        public const UInt16 OP_MUL = 1200;
        public const UInt16 OP_FDIV = 1300;
        public const UInt16 OP_DIV = 1400;
        public const UInt16 OP_MOD = 1500;

        public const UInt16 OP_GREATER = 2000;
        public const UInt16 OP_GE = 2100;
        public const UInt16 OP_LESS = 2200;
        public const UInt16 OP_LE = 2300;
        public const UInt16 OP_EQUAL = 2400;
        public const UInt16 OP_NOT_EQUAL = 2500;



        public const UInt16 OP_PUSH = 3000;
        public const UInt16 OP_AND = 4000;
        public const UInt16 OP_OR = 4100;
        public const UInt16 OP_MINUS = 5000;
        public const UInt16 OP_NOT = 6000;

        public const UInt16 OP_PUSH_V3 = 7000;
        public const UInt16 OP_PUSH_V2 = 8000;
        public const UInt16 OP_EOF = 19999;

        //操作数类型
        public const UInt16 oprd_int = 0;
        public const UInt16 oprd_uint = 1;
        public const UInt16 oprd_float = 2;
        public const UInt16 oprd_double = 3;
        public const UInt16 oprd_long = 4;
        public const UInt16 oprd_ulong = 5;
        public const UInt16 oprd_short = 6;
        public const UInt16 oprd_ushort = 7;
        public const UInt16 oprd_boolean = 8;
        
        public const UInt16 oprd_Vector3 = 10;
        public const UInt16 oprd_Vector2 = 11;
        public const UInt16 oprd_enum = 20;
        public const UInt16 oprd_obj = 21;
    }

    public struct OVMOperate
    {
        public UInt16 operate;
        public Union operand;
    }
}
