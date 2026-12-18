namespace com.buf.battlescriptx
{
    public interface IUnityValue { }
    public class UnityVector2 : IUnityValue { }
    public class UnityVector3 : IUnityValue { }
    public class UnityVector4 : IUnityValue { }
    public class UnityQuaternion : IUnityValue { }
    public class UnityRect : IUnityValue { }
    public class UnityColor : IUnityValue { }

    public class UnityValue<T> where T : IUnityValue
    {
        private float[] Data = new float[4] { 0f, 0f, 0f, 0f };
        private int Size
        {
            get
            {
                if (this is UnityValue<UnityVector2>)
                {
                    return 2;
                }
                else if (this is UnityValue<UnityVector3>)
                {
                    return 3;
                }
                else if (this is UnityValue<UnityVector4>)
                {
                    return 4;
                }
                else if (this is UnityValue<UnityQuaternion>)
                {
                    return 4;
                }
                else if (this is UnityValue<UnityRect>)
                {
                    return 4;
                }
                else if (this is UnityValue<UnityColor>)
                {
                    return 4;
                }
                else
                {
                    return 0;
                }
            }
        }

        public UnityValue(float x = 0f, float y = 0f, float z = 0f, float w = 0f)
        {
            this.Data[0] = x;
            this.Data[1] = y;
            this.Data[2] = z;
            this.Data[3] = w;
        }

        public float this[int index]
        {
            get
            {
                if (index >= this.Size)
                {
                    return 0f;
                }
                return this.Data[index];
            }
            set
            {
                if (index >= this.Size)
                {
                    return;
                }
                this.Data[index] = value;
            }
        }

        public static UnityValue<T> operator -(UnityValue<T> a)
        {
            var res = new UnityValue<T>();
            for (int i = 0; i < res.Size; i++)
            {
                res[i] = 0f - a[i];
            }
            return res;
        }

        public static UnityValue<T> operator +(UnityValue<T> a, UnityValue<T> b)
        {
            var res = new UnityValue<T>();
            for (int i = 0; i < res.Size; i++)
            {
                res[i] = a[i] + b[i];
            }
            return res;
        }

        public static UnityValue<T> operator -(UnityValue<T> a, UnityValue<T> b)
        {
            var res = new UnityValue<T>();
            for (int i = 0; i < res.Size; i++)
            {
                res[i] = a[i] - b[i];
            }
            return res;
        }

        public static bool operator ==(UnityValue<T> a, UnityValue<T> b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
            {
                return false;
            }
            if (ReferenceEquals(a.Data, b.Data))
            {
                return true;
            }
            for (int i = 0; i < a.Size; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }
            return true;
        }

        public static bool operator !=(UnityValue<T> a, UnityValue<T> b)
        {
            return !(a == b);
        }

        public static float Dot(UnityValue<T> a, UnityValue<T> b)
        {
            float res = 0f;
            for (int i = 0; i < a.Size; i++)
            {
                res += a[i] * b[i];
            }
            return res;
        }

        public override bool Equals(object other)
        {
            if (!(other is UnityValue<T>)) return false;

            return this == (UnityValue<T>)other;
        }

        public bool Equals(UnityValue<T> other)
        {
            for (int i = 0; i < this.Size; i++)
            {
                if (this[i] != other[i])
                {
                    return false;
                }
            }
            return true;
        }

        public override int GetHashCode()
        {
            const int prime = 31; // 可以选择一个适合的质数作为哈希计算的基数
            int hash = 17; // 初始哈希值，选择一个非零的初始值

            for (int i = 0; i < this.Size; i++)
            {
                hash = hash * prime + this.Data[i].GetHashCode();
            }
            return hash;
        }
    }
}