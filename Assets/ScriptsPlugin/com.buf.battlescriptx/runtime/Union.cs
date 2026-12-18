#if !__CSharpLua__
using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using com.buf.battlescriptx;
using FP = Microsoft.MathLibs.Math.FP;

[StructLayout(LayoutKind.Explicit, Size = 16)]
public partial struct Union : IEquatable<Union>
{
    //字符串 hash -> string 映射表
    private static Dictionary<int, string> s_unionStrings = new Dictionary<int, string>();
    private static Dictionary<string, int> s_string2Ids = new Dictionary<string,int>();
    //清理字符串表
    public static void ClearUnionStringTable()
    {
        s_unionStrings.Clear();
        s_string2Ids.Clear();
    }

    public const byte TP_NULL = 0;
    public const byte TP_INT = 1;
    public const byte TP_UINT = 2;
    public const byte TP_LONG = 3;
    public const byte TP_ULONG = 4;
    public const byte TP_FLOAT = 5;
    public const byte TP_DOUBLE = 6;
    public const byte TP_VECTOR2 = 7;
    public const byte TP_VECTOR3 = 8;
    public const byte TP_STRING = 9; //索引表支持
    //public const byte TP_COLOR = 10; //不再支持
    public const byte TP_BOOL = 11;
    public const byte TP_FP = 12;
    public static List<string> typeNames = new List<string>()
    {
        "NULL", //0
        "int", //1
        "uint", //2
        "long", //3
        "ulong", //4
        "float", //5
        "double", //6
        "vector2", //7
        "vector3", //8
        "string", //9
        "invalid", //10
        "bool", //11
        "FP",
    };
    static string GetTypeName(byte tp)
    {
        if (tp < 0 || tp >= typeNames.Count)
        {
            return "invalid";
        }
        return typeNames[tp];
    }


    public bool IsEmpty()
    {
        return TP_NULL == valueType;
    }

    public void Set(int v)
    {
        valueType = TP_INT;
        intValue = v;
    }
    public void Set(uint v)
    {
        valueType = TP_UINT;
        uintValue = v;
    }
    public void Set(long v)
    {
        valueType = TP_LONG;
        longValue = v;
    }
    public void Set(ulong v)
    {
        valueType = TP_ULONG;
        ulongValue = v;
    }
    public void Set(float v)
    {
        valueType = TP_FLOAT;
        floatValue = v;
    }
    public void Set(double v)
    {
        valueType = TP_DOUBLE;
        doubleValue = v;
    }
    // public void Set(UnityValue<UnityVector2> v)
    // {
    //     valueType = TP_VECTOR2;
    //     Vector2Value = v;
    // }
    // public void Set(UnityValue<UnityVector3> v)
    // {
    //     valueType = TP_VECTOR3;
    //     Vector3Value = v;
    // }

    public void Set(FP v)
    {
        valueType = TP_FP;
        FPValue = v;
    }

    public UnityValue<UnityVector2> GetV2()
    {
        return (UnityValue<UnityVector2>)this;
    }
    public UnityValue<UnityVector3> GetV3()
    {
        return (UnityValue<UnityVector3>)this;
    }

    public void Set(string v)
    {
        valueType = TP_STRING;
        if (v == null)
        {
            stringIsNull = true;
            return;
        }
        int id = 0;// v.GetHashCode();
        
        if (!s_string2Ids.TryGetValue(v , out id))
        {
            //字符串不存在
            id = s_string2Ids.Count;
            s_string2Ids[v] = id;
        }

        s_unionStrings[id] = v;
        stringValue = id;
        stringIsNull = false;
    }
    //public void Set(Color v)
    //{
    //    valueType = TP_COLOR;
    //    ColorValue = v;
    //}

    public void Set(bool v)
    {
        valueType = TP_BOOL;
        boolValue = v;
    }

    /// <summary>
    /// The b
    /// </summary>
    [FieldOffset(0)]
    private bool boolValue;

    /// <summary>
    /// The i
    /// </summary>
    [FieldOffset(0)]
    private int intValue;

    [FieldOffset(0)]
    private uint uintValue;

    [FieldOffset(0)]
    private long longValue;

    [FieldOffset(0)]
    private ulong ulongValue;

    /// <summary>
    /// The f
    /// </summary>
    [FieldOffset(0)]
    private float floatValue;

    [FieldOffset(0)]
    private double doubleValue;
    /// <summary>
    /// The v3
    /// </summary>
    // [FieldOffset(0)]
    // private UnityValue<UnityVector3> Vector3Value;

    /// <summary>
    /// The v2
    /// </summary>
    // [FieldOffset(0)]
    // private UnityValue<UnityVector2> Vector2Value;

    //[FieldOffset(0)]
    //public Quaternion QuaternionValue;

    //[FieldOffset(0)]
    //private Color ColorValue;

    //string 转为用id 查表实现
    [FieldOffset(0)]
    private int stringValue;
    [FieldOffset(4)]
    private bool stringIsNull;

    [FieldOffset(12)]
    public byte valueType;

    [FieldOffset(0)]
    public FP FPValue;

    /// <summary>
    /// Performs an implicit conversion from <see cref="UVar"/> to <see cref="System.Single"/>.
    /// </summary>
    /// <param name="uvar">The uvar.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static explicit operator float(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                return (float)uvar.intValue;
            case TP_UINT:
                return (float)uvar.uintValue;
            case TP_LONG:
                return (float)uvar.longValue;
            case TP_ULONG :
                return (float)uvar.ulongValue;
            case TP_FLOAT:
                return uvar.floatValue;
            case TP_DOUBLE :
                return (float)uvar.doubleValue;
            case TP_VECTOR2 :
                throw new Exception("不支持 Vector2 到 float 的转换");
            case TP_VECTOR3:
                throw new Exception("不支持 Vector3 到 float 的转换");
            case TP_STRING:
                throw new Exception("不支持 string 到 float 的转换");
            case TP_NULL:
                return 0;
            //case TP_COLOR :
            //    throw new Exception("不支持 Color 到 float 的转换");
            case TP_BOOL :
                return (float)(uvar.boolValue?1:0);
            case TP_FP:
                return uvar.FPValue.AsFloat();
        }
        throw new Exception("error");
    }

    public static explicit operator FP(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                return uvar.intValue;
            case TP_UINT:
                return uvar.uintValue;
            case TP_LONG:
                return uvar.longValue;
            case TP_ULONG:
                return uvar.ulongValue;
            case TP_FLOAT:
                return uvar.floatValue;
            case TP_FP:
                return uvar.FPValue;
            case TP_DOUBLE:
                return uvar.doubleValue;
            case TP_VECTOR2:
                throw new Exception("不支持 Vector2 到 float 的转换");
            case TP_VECTOR3:
                throw new Exception("不支持 Vector3 到 float 的转换");
            case TP_STRING:
                throw new Exception("不支持 string 到 float 的转换");
            case TP_NULL:
                return 0;
            case TP_BOOL:
                return (uvar.boolValue ? 1 : 0);
        }
        throw new Exception("error");
    }

    public static explicit operator double(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                return (double)uvar.intValue;
            case TP_UINT:
                return (double)uvar.uintValue;
            case TP_LONG:
                return (double)uvar.longValue;
            case TP_ULONG:
                return (double)uvar.ulongValue;
            case TP_FLOAT:
                return (double)uvar.floatValue;
            case TP_DOUBLE:
                return uvar.doubleValue;
            case TP_VECTOR2:
                throw new Exception("不支持 Vector2 到 double 的转换");
            case TP_VECTOR3:
                throw new Exception("不支持 Vector3 到 double 的转换");
            case TP_STRING:
                throw new Exception("不支持 string 到 double 的转换");
            case TP_NULL:
                return 0;
            //case TP_COLOR:
            //    throw new Exception("不支持 Color 到 double 的转换");
            case TP_BOOL:
                return (double)(uvar.boolValue ? 1 : 0);
            case TP_FP:
                return uvar.FPValue.AsDouble();
        }
        throw new Exception("error");
        //return uvar.doubleValue;
    }
    public static implicit operator Union(float f)
    {
        Union v = new Union
        {
            floatValue = f,
            valueType = TP_FLOAT,
        };
        return v;
    }


    public static implicit operator Union(FP f)
    {
        Union v = new Union
        {
            FPValue = f,
            valueType = TP_FP,
        };
        return v;
    }
    /// <summary>
    /// Performs an explicit conversion from <see cref="System.Single"/> to <see cref="Union"/>.
    /// </summary>
    /// <param name="f">The f.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static implicit operator Union(double d)
    {
        Union v = new Union
        {
            doubleValue = d,
            valueType = TP_DOUBLE,
        };
        return v;
    }

    /// <summary>
    /// Performs an implicit conversion from <see cref="Union"/> to <see cref="System.Int32"/>.
    /// </summary>
    /// <param name="uvar">The uvar.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static explicit operator int(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                return uvar.intValue;
            case TP_UINT:
                return (int)uvar.uintValue;
            case TP_LONG:
                return (int)uvar.longValue;
            case TP_ULONG:
                return (int)uvar.ulongValue;
            case TP_FLOAT:
                return (int)uvar.floatValue;
            case TP_DOUBLE:
                return (int)uvar.doubleValue;
            case TP_VECTOR2:
                throw new Exception("不支持 Vector2 到 int 的转换");
            case TP_VECTOR3:
                throw new Exception("不支持 Vector3 到 int 的转换");
            case TP_STRING:
                throw new Exception("不支持 string 到 int 的转换");
            case TP_NULL:
                return 0;
                //throw new Exception("不支持 null 到 int 的转换");
            //case TP_COLOR:
            //    throw new Exception("不支持 Color 到 int 的转换");
            case TP_BOOL:
                return (int)(uvar.boolValue ? 1 : 0);
            case TP_FP:
                return uvar.FPValue.AsInt();
        }
        throw new Exception("error");
        
    }

    /// <summary>
    /// Performs an explicit conversion from <see cref="System.Int32"/> to <see cref="Union"/>.
    /// </summary>
    /// <param name="i">The i.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static implicit operator Union(int i)
    {
        Union v = new Union
        {
            intValue = i,
            valueType = TP_INT,
        };
        return v;
    }

    //public static implicit operator GameObject(UVar uvar)
    //{
    //    return uvar.go;
    //}

    //public static explicit operator UVar(GameObject go)
    //{
    //    UVar v = new UVar
    //    {
    //        go = go,
    //        valueType = TP_GO,
    //    };
    //    return v;
    //}

    //public static implicit operator StateScriptComponent(UVar uvar)
    //{
    //    return uvar.ssc;
    //}

    //public static explicit operator UVar(StateScriptComponent ssc)
    //{
    //    UVar v = new UVar
    //    {
    //        ssc = ssc,
    //        valueType = TP_SSC,
    //    };
    //    return v;
    //}


    /// <summary>
    /// Performs an implicit conversion from <see cref="UVar"/> to <see cref="System.UInt32"/>.
    /// </summary>
    /// <param name="uvar">The uvar.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static explicit operator uint(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                return (uint)uvar.intValue;
            case TP_UINT:
                return uvar.uintValue;
            case TP_LONG:
                return (uint)uvar.longValue;
            case TP_ULONG:
                return (uint)uvar.ulongValue;
            case TP_FLOAT:
                return (uint)uvar.floatValue;
            case TP_DOUBLE:
                return (uint)uvar.doubleValue;
            case TP_VECTOR2:
                throw new Exception("不支持 Vector2 到 uint 的转换");
            case TP_VECTOR3:
                throw new Exception("不支持 Vector3 到 uint 的转换");
            case TP_STRING:
                throw new Exception("不支持 string 到 uint 的转换");
            case TP_NULL:
                return 0;
                //throw new Exception("不支持 null 到 uint 的转换");
            //case TP_COLOR:
            //    throw new Exception("不支持 Color 到 uint 的转换");
            case TP_BOOL:
                return (uint)(uvar.boolValue ? 1 : 0);
            case TP_FP:
                return (uint)uvar.FPValue.AsInt();
        }
        throw new Exception("error");        
    }

    public static explicit operator long(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                return (long)uvar.intValue;
            case TP_UINT:
                return (long)uvar.uintValue;
            case TP_LONG:
                return uvar.longValue;
            case TP_ULONG:
                return (long)uvar.ulongValue;
            case TP_FLOAT:
                return (long)uvar.floatValue;
            case TP_DOUBLE:
                return (long)uvar.doubleValue;
            case TP_VECTOR2:
                throw new Exception("不支持 Vector2 到 long 的转换");
            case TP_VECTOR3:
                throw new Exception("不支持 Vector3 到 long 的转换");
            case TP_STRING:
                throw new Exception("不支持 string 到 long 的转换");
            case TP_NULL:
                return 0;
            //case TP_COLOR:
            //    throw new Exception("不支持 Color 到 long 的转换");
            case TP_BOOL:
                return (long)(uvar.boolValue ? 1 : 0);
            case TP_FP:
                return (long)uvar.FPValue.AsInt();
        }
        throw new Exception("error");
        
    }

    public static explicit operator ulong(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                return (ulong)uvar.intValue;
            case TP_UINT:
                return (ulong)uvar.uintValue;
            case TP_LONG:
                return (ulong)uvar.longValue;
            case TP_ULONG:
                return (ulong)uvar.ulongValue;
            case TP_FLOAT:
                return (ulong)uvar.floatValue;
            case TP_DOUBLE:
                return (ulong)uvar.doubleValue;
            case TP_VECTOR2:
                throw new Exception("不支持 Vector2 到 ulong 的转换");
            case TP_VECTOR3:
                throw new Exception("不支持 Vector3 到 ulong 的转换");
            case TP_STRING:
                throw new Exception("不支持 string 到 ulong 的转换");
            case TP_NULL:
                return 0;
            //case TP_COLOR:
            //    throw new Exception("不支持 Color 到 ulong 的转换");
            case TP_BOOL:
                return (ulong)(uvar.boolValue ? 1 : 0);
            case TP_FP:
                return (ulong)uvar.FPValue.AsInt();
        }
        throw new Exception("error");
        
    }
    /// <summary>
    /// Performs an explicit conversion from <see cref="System.UInt32"/> to <see cref="Union"/>.
    /// </summary>
    /// <param name="ui">The UI.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static implicit operator Union(uint ui)
    {
        Union v = new Union
        {
            uintValue = ui,
            valueType = TP_UINT,
        };
        return v;
    }

    public static implicit operator Union(long l)
    {
        Union v = new Union
        {
            longValue = l,
            valueType = TP_LONG,
        };
        return v;
    }

    public static implicit operator Union(ulong ul)
    {
        Union v = new Union
        {
            ulongValue = ul,
            valueType = TP_ULONG,
        };
        return v;
    }

    /// <summary>
    /// Performs an implicit conversion from <see cref="Union"/> to <see cref="System.Boolean"/>.
    /// </summary>
    /// <param name="uvar">The uvar.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static explicit operator bool(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                return (bool)(uvar.intValue > 0);
            case TP_UINT:
                return (bool)(uvar.uintValue > 0);
            case TP_LONG:
                return (bool)(uvar.longValue > 0);
            case TP_ULONG:
                return (bool)(uvar.ulongValue > 0);
            case TP_FLOAT:
                return (bool)(uvar.floatValue>0);
            case TP_DOUBLE:
                return (bool)(uvar.doubleValue > 0);
            case TP_VECTOR2:
                throw new Exception("不支持 Vector2 到 bool 的转换");
            case TP_VECTOR3:
                throw new Exception("不支持 Vector3 到 bool 的转换");
            case TP_STRING:
                throw new Exception("不支持 string 到 bool 的转换");
            case TP_NULL:
                return false;
            //case TP_COLOR:
            //    throw new Exception("不支持 Color 到 bool 的转换");
            case TP_BOOL:
                return uvar.boolValue;
            case TP_FP:
                return (bool)(uvar.FPValue > 0);
        }
        throw new Exception("error");
        
    }

    /// <summary>
    /// Performs an explicit conversion from <see cref="System.Boolean"/> to <see cref="Union"/>.
    /// </summary>
    /// <param name="b">if set to <c>true</c> [b].</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static implicit operator Union(bool b)
    {
        Union v = new Union
        {
            boolValue = b,
            valueType = TP_BOOL,
        };
        return v;
    }

    /// <summary>
    /// Performs an implicit conversion from <see cref="Union"/> to <see cref="Vector3"/>.
    /// </summary>
    /// <param name="uvar">The uvar.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static explicit operator UnityValue<UnityVector3>(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                throw new Exception("不支持 int 到 Vector3 的转换");
            case TP_UINT:
                throw new Exception("不支持 uint 到 Vector3 的转换");
            case TP_LONG:
                throw new Exception("不支持 long 到 Vector3 的转换");
            case TP_ULONG:
                throw new Exception("不支持 ulong 到 Vector3 的转换");
            case TP_FLOAT:
                throw new Exception("不支持 float 到 Vector3 的转换");
            case TP_DOUBLE:
                throw new Exception("不支持 double 到 Vector3 的转换");
            // case TP_VECTOR2:
            //     return new UnityValue<UnityVector3>(uvar.Vector2Value[0], uvar.Vector2Value[1], 0);
            // case TP_VECTOR3:
            //     return uvar.Vector3Value;
            case TP_STRING:
                throw new Exception("不支持 string 到 Vector3 的转换");
            case TP_NULL:
                throw new Exception("不支持 null 到 Vector3 的转换");
            //case TP_COLOR:
            //    throw new Exception("不支持 Color 到 Vector3 的转换");
            case TP_BOOL:
                throw new Exception("不支持 bool 到 Vector3 的转换");
            case TP_FP:
                throw new Exception("不支持 FP 到 Vector3 的转换");
        }
        throw new Exception("error");        
    }

    /// <summary>
    /// Performs an explicit conversion from <see cref="Vector3"/> to <see cref="Union"/>.
    /// </summary>
    /// <param name="v3">The v3.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    // public static implicit operator Union(UnityValue<UnityVector3> v3)
    // {
    //     Union v = new Union
    //     {
    //         Vector3Value = v3,
    //         valueType = TP_VECTOR3,
    //     };
    //     return v;
    // }

    /// <summary>
    /// Performs an implicit conversion from <see cref="Union"/> to <see cref="Vector2"/>.
    /// </summary>
    /// <param name="uvar">The uvar.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    public static explicit operator UnityValue<UnityVector2>(Union uvar)
    {
        switch (uvar.valueType)
        {
            case TP_INT:
                throw new Exception("不支持 int 到 Vector2 的转换");
            case TP_UINT:
                throw new Exception("不支持 uint 到 Vector2 的转换");
            case TP_LONG:
                throw new Exception("不支持 long 到 Vector2 的转换");
            case TP_ULONG:
                throw new Exception("不支持 ulong 到 Vector2 的转换");
            case TP_FLOAT:
                throw new Exception("不支持 float 到 Vector2 的转换");
            case TP_DOUBLE:
                throw new Exception("不支持 double 到 Vector2 的转换");
            // case TP_VECTOR2:
            //     return uvar.Vector2Value;// new Vector3(uvar.Vector2Value.x, uvar.Vector2Value.y, 0);
            // case TP_VECTOR3:
            //     return new UnityValue<UnityVector2>(uvar.Vector3Value[0] , uvar.Vector3Value[1]);
            case TP_STRING:
                throw new Exception("不支持 string 到 Vector2 的转换");
            case TP_NULL:
                throw new Exception("不支持 null 到 Vector2 的转换");
            //case TP_COLOR:
            //    throw new Exception("不支持 Color 到 Vector3 的转换");
            case TP_BOOL:
                throw new Exception("不支持 bool 到 Vector2 的转换");
            case TP_FP:
                throw new Exception("不支持 FP 到 FPVector3 的转换");
        }
        throw new Exception("error");
        
    }

    /// <summary>
    /// Performs an explicit conversion from <see cref="Vector2"/> to <see cref="Union"/>.
    /// </summary>
    /// <param name="v2">The v2.</param>
    /// <returns>
    /// The result of the conversion.
    /// </returns>
    // public static implicit operator Union(UnityValue<UnityVector2> v2)
    // {
    //     Union v = new Union
    //     {
    //         Vector2Value = v2,
    //         valueType = TP_VECTOR2,
    //     };
    //     return v;
    // }


    //public static explicit operator Color(Union uvar)
    //{
    //    switch (uvar.valueType)
    //    {
    //        case TP_INT:
    //            throw new Exception("不支持 int 到 Color 的转换");
    //        case TP_UINT:
    //            throw new Exception("不支持 uint 到 Color 的转换");
    //        case TP_LONG:
    //            throw new Exception("不支持 long 到 Color 的转换");
    //        case TP_ULONG:
    //            throw new Exception("不支持 ulong 到 Color 的转换");
    //        case TP_FLOAT:
    //            throw new Exception("不支持 float 到 Color 的转换");
    //        case TP_DOUBLE:
    //            throw new Exception("不支持 double 到 Color 的转换");
    //        case TP_VECTOR2:
    //            throw new Exception("不支持 Vector2 到 Color 的转换");
    //        case TP_VECTOR3:
    //            throw new Exception("不支持 Vector3 到 Color 的转换");
    //        case TP_STRING:
    //            throw new Exception("不支持 string 到 Color 的转换");
    //        //case TP_COLOR:
    //        //    return uvar.ColorValue;
    //        case TP_BOOL:
    //            throw new Exception("不支持 bool 到 Color 的转换");
    //    }
    //    throw new Exception("error");        
    //}

    //public static implicit operator Union(Color clr)
    //{
    //    Union v = new Union
    //    {
    //        ColorValue = clr,
    //        valueType = TP_COLOR,
    //    };
    //    return v;
    //}

    public static explicit operator string(Union uvar)
    {
        if (uvar.valueType != TP_STRING)
        {
            return uvar.ToString();
        }

        if (uvar.stringIsNull)
        {
            return null;
        }
        var hash = uvar.stringValue;
        string existsStr = null;
        if (s_unionStrings.TryGetValue(hash, out existsStr))
        {
            return existsStr;
        }
        throw new Exception(string.Format("union 哈希值 {0} 无法找到对应的 string" , hash));
    }

    public static implicit operator Union(string str)
    {
        Union v = new Union
        {
            valueType = TP_STRING,
        };
        v.Set(str);
        return v;
    }

    public static Union operator +(Union a)
    {
        return a;
    }
    public static Union operator -(Union a)
    {
        switch (a.valueType)
        {
            case TP_INT:
                {
                    var u = new Union();
                    u.Set(-a.intValue);
                    return u;
                }
            case TP_UINT:
                return a;
            case TP_LONG:
                {
                    var u = new Union();
                    u.Set(-a.longValue);
                    return u;
                }
            case TP_ULONG:
                return a;
            case TP_FLOAT:
                {
                    var u = new Union();
                    u.Set(-a.floatValue);
                    return u;
                }
            case TP_DOUBLE:
                {
                    var u = new Union();
                    u.Set(-a.doubleValue);
                    return u;
                }
            // case TP_VECTOR2:
            //     {
            //         var u = new Union();
            //         u.Set(-a.Vector2Value);
            //         return u;
            //     }
            // case TP_VECTOR3:
            //     {
            //         var u = new Union();
            //         u.Set(-a.Vector3Value);
            //         return u;
            //     }
            case TP_STRING:
                throw new System.Exception("Union.- 不支持 bool");
            case TP_NULL:
                {
                    throw new System.Exception("Union.- 不支持 null");
                }
            //case TP_COLOR:
            //    throw new System.Exception("Union.- 不支持 Color");
            case TP_BOOL:
                {
                    var u = new Union();
                    u.Set(!a.boolValue);
                    return u;
                }
            case TP_FP:
                {
                    var u = new Union();
                    u.Set(-a.FPValue);
                    return u;
                }
        }
        throw new System.Exception("Union.- 不支持的类型");
    }

    public static Union operator +(Union a, Union b)
    {
        if (a.valueType != b.valueType)
        {
            //throw new System.Exception("Union.+ 不支持 不同类型间的运算");
            throw new System.Exception(string.Format("Union.+ 不支持不同类型间的运算,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }

        if (a.valueType == TP_NULL || b.valueType == TP_NULL)
        {
            //throw new System.Exception("Union.+ 不支持 null");
            throw new System.Exception(string.Format("Union.+ 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        switch (a.valueType)
        {
            //case TP_NULL:
            //    //throw new System.Exception("Union.+ 不支持 null");
            //    throw new System.Exception(string.Format("Union.+ 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
            case TP_INT:
                {
                    var u = new Union();
                    u.Set(a.intValue + b.intValue);
                    return u;
                }
            case TP_UINT:
                {
                    var u = new Union();
                    u.Set(a.uintValue + b.uintValue);
                    return u;
                }
            case TP_LONG:
                {
                    var u = new Union();
                    u.Set(a.longValue + b.longValue);
                    return u;
                }
            case TP_ULONG:
                {
                    var u = new Union();
                    u.Set(a.ulongValue + b.ulongValue);
                    return u;
                }
            case TP_FLOAT:
                {
                    var u = new Union();
                    u.Set(a.floatValue + b.floatValue);
                    return u;
                }
            case TP_DOUBLE:
                {
                    var u = new Union();
                    u.Set(a.doubleValue + b.doubleValue);
                    return u;
                }
            // case TP_VECTOR2:
            //     {
            //         var u = new Union();
            //         u.Set(a.Vector2Value + b.Vector2Value);
            //         return u;
            //     }
            // case TP_VECTOR3:
            //     {
            //         var u = new Union();
            //         u.Set(a.Vector3Value + b.Vector3Value);
            //         return u;
            //     }
            case TP_STRING:
                {
                    var u = new Union();
                    u.Set(a.stringValue + b.stringValue);
                    return u;
                }
            //case TP_COLOR:
            //    {
            //        var u = new Union();
            //        u.Set(a.ColorValue + b.ColorValue);
            //        return u;
            //    }
            case TP_BOOL:
                {
                    var u = new Union();
                    u.Set(a.boolValue | b.boolValue);
                    return u;
                }
            case TP_FP:
                {
                    var u = new Union();
                    u.Set(a.FPValue + b.FPValue);
                    return u;
                }
        }
        throw new System.Exception("Union.+ 不支持的类型");
    }

    public static Union operator -(Union a, Union b)
    {
        if (a.valueType != b.valueType)
        {
            //throw new System.Exception("Union.- 不支持 不同类型间的运算");
            throw new System.Exception(string.Format("Union.- 不支持不同类型间的运算,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        if (a.valueType == TP_NULL || b.valueType == TP_NULL)
        {
            //throw new System.Exception("Union./ 不支持 null");
            throw new System.Exception(string.Format("Union.- 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        switch (a.valueType)
        {
            //case TP_NULL:
            //    throw new System.Exception(string.Format("Union.- 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
            case TP_INT:
                {
                    var u = new Union();
                    u.Set(a.intValue - b.intValue);
                    return u;
                }
            case TP_UINT:
                {
                    var u = new Union();
                    u.Set(a.uintValue - b.uintValue);
                    return u;
                }
            case TP_LONG:
                {
                    var u = new Union();
                    u.Set(a.longValue - b.longValue);
                    return u;
                }
            case TP_ULONG:
                {
                    var u = new Union();
                    u.Set(a.ulongValue - b.ulongValue);
                    return u;
                }
            case TP_FLOAT:
                {
                    var u = new Union();
                    u.Set(a.floatValue - b.floatValue);
                    return u;
                }
            case TP_DOUBLE:
                {
                    var u = new Union();
                    u.Set(a.doubleValue - b.doubleValue);
                    return u;
                }
            // case TP_VECTOR2:
            //     {
            //         var u = new Union();
            //         u.Set(a.Vector2Value - b.Vector2Value);
            //         return u;
            //     }
            // case TP_VECTOR3:
            //     {
            //         var u = new Union();
            //         u.Set(a.Vector3Value - b.Vector3Value);
            //         return u;
            //     }
            case TP_STRING:
                return a;
            //case TP_COLOR:
            //    {
            //        var u = new Union();
            //        u.Set(a.ColorValue - b.ColorValue);
            //        return u;
            //    }
            case TP_BOOL:
                throw new System.Exception("Union.-2 不支持 bool");
            case TP_FP:
                {
                    var u = new Union();
                    u.Set(a.FPValue - b.FPValue);
                    return u;
                }
        }
        throw new System.Exception("Union.- 不支持的类型");
    }

    public static Union operator *(Union a, Union b)
    {
        if (a.valueType != b.valueType)
        {
            //throw new System.Exception("Union.- 不支持 不同类型间的运算");
            throw new System.Exception(string.Format("Union.* 不支持不同类型间的运算,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }

        if (a.valueType == TP_NULL || b.valueType == TP_NULL)
        {
            //throw new System.Exception("Union.* 不支持 null");
            throw new System.Exception(string.Format("Union.* 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        switch (a.valueType)
        {
            case TP_INT:
                {
                    var u = new Union();
                    u.Set(a.intValue * b.intValue);
                    return u;
                }
            case TP_UINT:
                {
                    var u = new Union();
                    u.Set(a.uintValue * b.uintValue);
                    return u;
                }
            case TP_LONG:
                {
                    var u = new Union();
                    u.Set(a.longValue * b.longValue);
                    return u;
                }
            case TP_ULONG:
                {
                    var u = new Union();
                    u.Set(a.ulongValue * b.ulongValue);
                    return u;
                }
            case TP_FLOAT:
                {
                    var u = new Union();
                    u.Set(a.floatValue * b.floatValue);
                    return u;
                }
            case TP_DOUBLE:
                {
                    var u = new Union();
                    u.Set(a.doubleValue * b.doubleValue);
                    return u;
                }
            // case TP_VECTOR2:
            //     throw new System.Exception("Union./ 不支持 Vector2");
            // case TP_VECTOR3:
            //     {
            //         var u = new Union();
            //         u.Set(UnityValue<UnityVector3>.Dot(a.Vector3Value, b.Vector3Value));
            //         return u;
            //     }
            case TP_STRING:
                throw new System.Exception("Union./ 不支持 String");
            //case TP_COLOR:
            //    throw new System.Exception("Union./ 不支持 Color");
            case TP_BOOL:
                throw new System.Exception("Union./ 不支持 bool");
            case TP_FP:
                {
                    var u = new Union();
                    u.Set(a.FPValue * b.FPValue);
                    return u;
                }
        }
        throw new System.Exception("Union.* 不支持的类型");
    }

    public static Union operator /(Union a, Union b)
    {
        if (a.valueType != b.valueType)
        {
            //throw new System.Exception("Union.- 不支持 不同类型间的运算");
            throw new System.Exception(string.Format("Union./ 不支持不同类型间的运算,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        if (a.valueType == TP_NULL || b.valueType == TP_NULL)
        {
            //throw new System.Exception("Union./ 不支持 null");
            throw new System.Exception(string.Format("Union./ 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        switch (a.valueType)
        {
            case TP_INT:
                {
                    var u = new Union();
                    u.Set(a.intValue / b.intValue);
                    return u;
                }
            case TP_UINT:
                {
                    var u = new Union();
                    u.Set(a.uintValue / b.uintValue);
                    return u;
                }
            case TP_LONG:
                {
                    var u = new Union();
                    u.Set(a.longValue / b.longValue);
                    return u;
                }
            case TP_ULONG:
                {
                    var u = new Union();
                    u.Set(a.ulongValue / b.ulongValue);
                    return u;
                }
            case TP_FLOAT:
                {
                    var u = new Union();
                    u.Set(a.floatValue / b.floatValue);
                    return u;
                }
            case TP_DOUBLE:
                {
                    var u = new Union();
                    u.Set(a.doubleValue / b.doubleValue);
                    return u;
                }
            case TP_VECTOR2:
                throw new System.Exception("Union./ 不支持 Vector2");
            case TP_VECTOR3:
                throw new System.Exception("Union./ 不支持 Vector3");
            case TP_STRING:
                throw new System.Exception("Union./ 不支持 String");
            //case TP_COLOR:
            //    throw new System.Exception("Union./ 不支持 Color");
            case TP_BOOL:
                throw new System.Exception("Union./ 不支持 bool");
            case TP_FP:
                {
                    var u = new Union();
                    u.Set(a.FPValue / b.FPValue);
                    return u;
                }
        }
        throw new System.Exception("Union./ 不支持的类型");
    }

    public static bool operator >(Union a, Union b)
    {
        if (a.valueType != b.valueType)
        {
            //throw new System.Exception("Union.> 不支持 不同类型间的运算");
            throw new System.Exception(string.Format("Union.> 不支持 不同类型间的运算,企图比较类型 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }

        if (a.valueType == TP_NULL || b.valueType == TP_NULL)
        {
            //throw new System.Exception("Union./ 不支持 null");
            throw new System.Exception(string.Format("Union.> 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }

        switch (a.valueType)
        {
            case TP_INT:
                return a.intValue > b.intValue;
            case TP_UINT:
                return a.uintValue > b.uintValue;
            case TP_LONG:
                return a.longValue > b.longValue;
            case TP_ULONG:
                return a.ulongValue > b.ulongValue;
            case TP_FLOAT:
                return a.floatValue > b.floatValue;
            case TP_DOUBLE:
                return a.doubleValue > b.doubleValue;
            case TP_VECTOR2:
                throw new System.Exception("Union.> 不支持 Vector2");
            case TP_VECTOR3:
                throw new System.Exception("Union.> 不支持 Vector3");
            case TP_STRING:
                return (a.stringValue.CompareTo(b.stringValue)) > 0;
            case TP_NULL:
                throw new System.Exception("Union.> 不支持 null");
            //case TP_COLOR:
            //    throw new System.Exception("Union.> 不支持 Color");
            case TP_BOOL:
                throw new System.Exception("Union.> 不支持 bool");
            case TP_FP:
                return a.FPValue > b.FPValue;
        }
        throw new System.Exception("Union.> 不支持的类型");
    }

    public static bool operator <(Union a, Union b)
    {
        if (a.valueType != b.valueType)
        {
            //throw new System.Exception("Union.< 不支持 不同类型间的运算");
            throw new System.Exception(string.Format("Union.< 不支持 不同类型间的运算,企图比较类型 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        if (a.valueType == TP_NULL || b.valueType == TP_NULL)
        {
            //throw new System.Exception("Union./ 不支持 null");
            throw new System.Exception(string.Format("Union.< 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        switch (a.valueType)
        {
            case TP_INT:
                return a.intValue < b.intValue;
            case TP_UINT:
                return a.uintValue < b.uintValue;
            case TP_LONG:
                return a.longValue < b.longValue;
            case TP_ULONG:
                return a.ulongValue < b.ulongValue;
            case TP_FLOAT:
                return a.floatValue < b.floatValue;
            case TP_DOUBLE:
                return a.doubleValue < b.doubleValue;
            case TP_VECTOR2:
                throw new System.Exception("Union.< 不支持 Vector2");
            case TP_VECTOR3:
                throw new System.Exception("Union.< 不支持 Vector3");
            case TP_STRING:
                return (a.stringValue.CompareTo(b.stringValue)) < 0;
            case TP_NULL:
                throw new System.Exception("Union.< 不支持 null");
            //case TP_COLOR:
            //    throw new System.Exception("Union.> 不支持 Color");
            case TP_BOOL:
                throw new System.Exception("Union.> 不支持 bool");
            case TP_FP:
                return a.FPValue < b.FPValue;
        }
        throw new System.Exception("Union.> 不支持的类型");
    }
    public static bool operator >=(Union a, Union b)
    {
        if (a.valueType != b.valueType)
        {
            //throw new System.Exception("Union.>= 不支持 不同类型间的运算");
            throw new System.Exception(string.Format("Union.>= 不支持 不同类型间的运算,企图比较类型 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        if (a.valueType == TP_NULL || b.valueType == TP_NULL)
        {
            //throw new System.Exception("Union./ 不支持 null");
            throw new System.Exception(string.Format("Union.>= 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        switch (a.valueType)
        {
            case TP_INT:
                return a.intValue >= b.intValue;
            case TP_UINT:
                return a.uintValue >= b.uintValue;
            case TP_LONG:
                return a.longValue >= b.longValue;
            case TP_ULONG:
                return a.ulongValue >= b.ulongValue;
            case TP_FLOAT:
                return a.floatValue >= b.floatValue;
            case TP_DOUBLE:
                return a.doubleValue >= b.doubleValue;
            case TP_VECTOR2:
                throw new System.Exception("Union.>= 不支持 Vector2");
            case TP_VECTOR3:
                throw new System.Exception("Union.>= 不支持 Vector3");
            case TP_STRING:
                return (a.stringValue.CompareTo(b.stringValue)) >= 0;
            case TP_NULL:
                throw new System.Exception("Union.>= 不支持 null");
            //case TP_COLOR:
            //    throw new System.Exception("Union.>= 不支持 Color");
            case TP_BOOL:
                throw new System.Exception("Union.>= 不支持 bool");
            case TP_FP:
                return a.FPValue >= b.FPValue;
        }
        throw new System.Exception("Union.>= 不支持的类型");
    }
    public static bool operator <=(Union a, Union b)
    {
        if (a.valueType != b.valueType)
        {
            //throw new System.Exception("Union.<= 不支持 不同类型间的运算");
            throw new System.Exception(string.Format("Union.<= 不支持 不同类型间的运算,企图比较类型 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        if (a.valueType == TP_NULL || b.valueType == TP_NULL)
        {
            //throw new System.Exception("Union./ 不支持 null");
            throw new System.Exception(string.Format("Union.<= 不支持 null,企图计算 {0} 和 {1} ", GetTypeName(a.valueType), GetTypeName(b.valueType)));
        }
        switch (a.valueType)
        {
            case TP_INT:
                return a.intValue <= b.intValue;
            case TP_UINT:
                return a.uintValue <= b.uintValue;
            case TP_LONG:
                return a.longValue <= b.longValue;
            case TP_ULONG:
                return a.ulongValue <= b.ulongValue;
            case TP_FLOAT:
                return a.floatValue <= b.floatValue;
            case TP_DOUBLE:
                return a.doubleValue <= b.doubleValue;
            case TP_VECTOR2:
                throw new System.Exception("Union.<= 不支持 Vector2");
            case TP_VECTOR3:
                throw new System.Exception("Union.<= 不支持 Vector3");
            case TP_STRING:
                return (a.stringValue.CompareTo(b.stringValue)) <= 0;
            case TP_NULL:
                throw new System.Exception("Union.<= 不支持 null");
            //case TP_COLOR:
            //    throw new System.Exception("Union.<= 不支持 Color");
            case TP_BOOL:
                throw new System.Exception("Union.<= 不支持 bool");
            case TP_FP:
                return a.FPValue <= b.FPValue;
        }
        throw new System.Exception("Union.<= 不支持的类型");
    }

    public static bool operator ==(Union a, Union b)
    {
        return a.Equals(b);
    }

    public static bool operator !=(Union a, Union b)
    {
        return !a.Equals(b);
    }

    public override string ToString()
    {
        switch (valueType)
        {
            case TP_INT:
                return intValue.ToString();
            case TP_UINT:
                return uintValue.ToString();
            case TP_LONG:
                return longValue.ToString();
            case TP_ULONG:
                return ulongValue.ToString();
            case TP_FLOAT:
                return floatValue.ToString();
            case TP_DOUBLE:
                return doubleValue.ToString();
            // case TP_VECTOR2:
            //     return Vector2Value.ToString();
            // case TP_VECTOR3:
            //     return Vector3Value.ToString();
            case TP_STRING:
                return (string)this;
            //case TP_COLOR:
            //    return string.Format("{0} Color", ColorValue);
            case TP_BOOL:
                return boolValue.ToString();
            case TP_NULL:
                return "Union.NULL";
            case TP_FP:
                return FPValue.ToString();
        }
        throw new System.Exception("Union.ToSTring() 不支持的类型");
    }
    public int CompareTo(Union b)
    {
        if (valueType != b.valueType)
        {
            throw new System.Exception(string.Format("Union.CompareTo 不支持 不同类型间的运算,企图比较类型 {0} 和 {1} ", GetTypeName(valueType) , GetTypeName(b.valueType)));
        }

        switch (valueType)
        {
            case TP_INT:
                return intValue.CompareTo(b.intValue);
            case TP_UINT:
                return uintValue.CompareTo(b.uintValue);
            case TP_LONG:
                return longValue.CompareTo(b.longValue);
            case TP_ULONG:
                return ulongValue.CompareTo(b.ulongValue);
            case TP_FLOAT:
                return floatValue.CompareTo(b.floatValue);
            case TP_DOUBLE:
                return doubleValue.CompareTo(b.doubleValue);
            case TP_STRING:
                var aStr = (string)this;                
                var bStr = (string)b;
                if (aStr == null && bStr == null) return 0;
                if (aStr == null) return -1;
                if (bStr == null) return 1;
                return aStr.CompareTo(bStr);
            case TP_BOOL:
                return boolValue.CompareTo(b.boolValue);
            case TP_NULL:
                return 0;
            case TP_FP:
                return FPValue.CompareTo(b.FPValue);

        }
        throw new System.Exception("Union.CompareTo 不支持的类型");
    }


    //public override bool Equals(object obj)
    //{
    //    if (obj is Union)
    //    {
    //        return this == (Union)(obj);
    //    }
    //    return false;
    //}

    public override int GetHashCode()
    {
        switch (valueType)
        {
            case TP_INT:
                return intValue.GetHashCode();
            case TP_UINT:
                return uintValue.GetHashCode();
            case TP_LONG:
                return longValue.GetHashCode();
            case TP_ULONG:
                return ulongValue.GetHashCode();
            case TP_FLOAT:
                return floatValue.GetHashCode();
            case TP_DOUBLE:
                return doubleValue.GetHashCode();
            // case TP_VECTOR2:
            //     return Vector2Value.GetHashCode();
            // case TP_VECTOR3:
            //     return Vector3Value.GetHashCode();
            case TP_STRING:
                if (stringIsNull)
                {
                    return -1;
                }
                return ((string)this).GetHashCode();
            //case TP_COLOR:
            //    return string.Format("{0} Color", ColorValue);
            case TP_BOOL:
                return boolValue.GetHashCode();
            case TP_NULL:
                return 0;
            case TP_FP:
                return FPValue.GetHashCode();
        }
        throw new System.Exception("Union.GetHashCode() 不支持的类型");
    }

    public bool Equals(Union other)
    {
        if (valueType != other.valueType) return false;
        switch (valueType)
        {
            case TP_INT:
                return intValue == other.intValue;
            case TP_UINT:
                return uintValue == other.uintValue;
            case TP_LONG:
                return longValue == other.longValue;
            case TP_ULONG:
                return ulongValue == other.ulongValue;
            case TP_FLOAT:
                return floatValue == other.floatValue;
            case TP_DOUBLE:
                return doubleValue == other.doubleValue;
            // case TP_VECTOR2:
            //     return Vector2Value == other.Vector2Value;
            // case TP_VECTOR3:
            //     return Vector3Value == other.Vector3Value;
            case TP_STRING:
                return (stringIsNull ==other.stringIsNull && stringValue == other.stringValue);
            //case TP_COLOR:
            //    return (a.ColorValue == b.ColorValue);
            case TP_BOOL:
                return (boolValue == other.boolValue);
            case TP_NULL:
                return true;
            case TP_FP:
                return FPValue == other.FPValue;
        }
        throw new System.Exception("Union.==不支持的类型");
    }
}

public struct UnionComparer : IEqualityComparer<Union>
{
    public bool Equals(Union x, Union y)
    {
        return x.Equals(y);
    }

    public int GetHashCode(Union obj)
    {
        return obj.GetHashCode();
    }

    public static UnionComparer UnionComparerInstance;
}
//}
#endif