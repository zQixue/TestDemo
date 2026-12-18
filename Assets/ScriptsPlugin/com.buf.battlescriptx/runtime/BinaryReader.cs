using System.IO;
using com.buf.battlescriptx;
using Microsoft.MathLibs.Math;
#if __CSharpLua__
using Union = System.Object;
#endif
using com.buf.battlePus.common;
public class BinaryReaderBase
{

    public static Union ReadUnion(BinaryReader br)
    {
        var tp = br.ReadByte();
        switch (tp)
        {
            case 101:
                return (Union)ReadInt32(br);
            case 102:
                return (Union)ReadSingle(br);
            case 103:
                return (Union)ReadBoolean(br);
            // case 104:
            //     return (Union)ReadVector2(br);
            // case 105:
            //     return (Union)ReadVector3(br);
            //case 106:
            //    return (Union)ReadQuaternion(br);
            case 107:
                return (Union)ReadDouble(br);
            case 108:
                return (Union)ReadUInt32(br);
            case 120:
                return (Union)ReadString(br);
            case 121:
                return ReadFP(br);
        }
#if !NO_LOG
        if (StateScriptGlobal.Debuger != null) StateScriptGlobal.Debuger.LogError(string.Format("ReadUnion, id == {0} , error", tp));
#endif
        return (Union)0;
    }

    public static int ReadInt32(BinaryReader br)
    {
        return br.ReadInt32();
    }

    public static int[] ReadIntArray(BinaryReader br)
    {
        uint iCount = br.ReadUInt32();
        if (iCount == 0) return null;
        int[] res = new int[iCount];
        for (int i = 0; i < iCount; i++)
        {
            res[i] = br.ReadInt32();
        }
        return res;
    }


    public static short ReadInt16(BinaryReader br)
    {
        return br.ReadInt16();
    }

    public static byte ReadByte(BinaryReader br)
    {
        return br.ReadByte();
    }
    public static uint ReadUInt32(BinaryReader br)
    {
        return br.ReadUInt32();
    }


    public static ushort ReadUInt16(BinaryReader br)
    {
        return br.ReadUInt16();
    }

    public static sbyte ReadSByte(BinaryReader br)
    {
        return br.ReadSByte();
    }
    public static char ReadChar(BinaryReader br)
    {
        return br.ReadChar();
    }

    public static double ReadDouble(BinaryReader br)
    {
        return br.ReadDouble();
    }

    public static float ReadSingle(BinaryReader br)
    {
        return br.ReadSingle();
    }

    public static bool ReadBoolean(BinaryReader br)
    {
        return br.ReadBoolean();
    }

    public static FP ReadFP(BinaryReader br)
    {
        return FP.FromRaw(br.ReadInt64());
    }

    // public static UnityValue<UnityVector3> ReadVector3(BinaryReader br)
    // {
    //     return new UnityValue<UnityVector3>(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
    // }

    // public static UnityValue<UnityVector2> ReadVector2(BinaryReader br)
    // {
    //     return new UnityValue<UnityVector2>(br.ReadSingle(), br.ReadSingle());
    // }

    // public static UnityValue<UnityQuaternion> ReadQuaternion(BinaryReader br)
    // {
    //     return new UnityValue<UnityQuaternion>(br.ReadSingle(), br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
    // }

    // public static UnityValue<UnityRect> ReadRect(BinaryReader br)
    // {
    //     var left = br.ReadSingle();
    //     var top = br.ReadSingle();
    //     var right = br.ReadSingle();
    //     var bottom = br.ReadSingle();
    //     return new UnityValue<UnityRect>(left, top, right - left, top - bottom);
    // }

    public static string ReadString(BinaryReader br)
    {
        return br.ReadString();
    }

    // public static UnityValue<UnityColor> ReadColor(BinaryReader br)
    // {
    //     var clrData = br.ReadInt32();
    //     return new UnityValue<UnityColor>((byte)((clrData >> 16) & 0xFF), (byte)((clrData >> 8) & 0xFF), (byte)(clrData & 0xFF), (byte)((clrData >> 24) & 0xFF));
    // }
}