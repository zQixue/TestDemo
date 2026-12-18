#region License

/*
MIT License
Copyright © 2006 The Mono.Xna Team

All rights reserved.

Authors
 * Alan McGovern

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

#endregion License

using System;

namespace Microsoft.MathLibs.Math
{
    [Serializable]
    public struct Fix64Vector2 : IEquatable<Fix64Vector2>
    {
        #region Private Fields

        private static Fix64Vector2 zeroVector = new Fix64Vector2(0, 0);
        private static Fix64Vector2 oneVector = new Fix64Vector2(1, 1);

        private static Fix64Vector2 rightVector = new Fix64Vector2(1, 0);
        private static Fix64Vector2 leftVector = new Fix64Vector2(-1, 0);

        private static Fix64Vector2 upVector = new Fix64Vector2(0, 1);
        private static Fix64Vector2 downVector = new Fix64Vector2(0, -1);

        #endregion Private Fields

        #region Public Fields

        public FP X;
        public FP Y;

        #endregion Public Fields

        #region Properties

        public static Fix64Vector2 Zero
        {
            get { return zeroVector; }
        }

        public static Fix64Vector2 One
        {
            get { return oneVector; }
        }

        public static Fix64Vector2 Right
        {
            get { return rightVector; }
        }

        public static Fix64Vector2 Left
        {
            get { return leftVector; }
        }

        public static Fix64Vector2 Up
        {
            get { return upVector; }
        }

        public static Fix64Vector2 Down
        {
            get { return downVector; }
        }

        #endregion Properties

        #region Constructors

        /// <summary>
        /// Constructor foe standard 2D vector.
        /// </summary>
        /// <param name="x">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="y">
        /// A <see cref="System.Single"/>
        /// </param>
        public Fix64Vector2(FP x, FP y)
        {
            this.X = x;
            this.Y = y;
        }

        /// <summary>
        /// Constructor for "square" vector.
        /// </summary>
        /// <param name="value">
        /// A <see cref="System.Single"/>
        /// </param>
        public Fix64Vector2(FP value)
        {
            this.X = value;
            this.Y = value;
        }

        // public Fix64Vector2(Vector2 vec)
        // {
        //     this.X = vec.x;
        //     this.Y = vec.y;
        // }

        // public Fix64Vector2(Vector3 vec)
        // {
        //     this.X = vec.x;
        //     this.Y = vec.y;
        // }

        public void Set(FP x, FP y)
        {
            this.X = x;
            this.Y = y;
        }

        #endregion Constructors

        #region Public Methods

        public static void Reflect(ref Fix64Vector2 vector, ref Fix64Vector2 normal, out Fix64Vector2 result)
        {
            FP dot = Dot(vector, normal);
            result.X = vector.X - ((2f * dot) * normal.X);
            result.Y = vector.Y - ((2f * dot) * normal.Y);
        }

        public static Fix64Vector2 Reflect(Fix64Vector2 vector, Fix64Vector2 normal)
        {
            Fix64Vector2 result;
            Reflect(ref vector, ref normal, out result);
            return result;
        }

        public static Fix64Vector2 Add(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            value1.X += value2.X;
            value1.Y += value2.Y;
            return value1;
        }

        public static void Add(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out Fix64Vector2 result)
        {
            result.X = value1.X + value2.X;
            result.Y = value1.Y + value2.Y;
        }

        public static Fix64Vector2 Barycentric(Fix64Vector2 value1, Fix64Vector2 value2, Fix64Vector2 value3, FP amount1, FP amount2)
        {
            return new Fix64Vector2(
                Fix64Math.Barycentric(value1.X, value2.X, value3.X, amount1, amount2),
                Fix64Math.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2));
        }

        public static void Barycentric(ref Fix64Vector2 value1, ref Fix64Vector2 value2, ref Fix64Vector2 value3, FP amount1,
                                        FP amount2, out Fix64Vector2 result)
        {
            result = new Fix64Vector2(
                Fix64Math.Barycentric(value1.X, value2.X, value3.X, amount1, amount2),
                Fix64Math.Barycentric(value1.Y, value2.Y, value3.Y, amount1, amount2));
        }

        public static Fix64Vector2 CatmullRom(Fix64Vector2 value1, Fix64Vector2 value2, Fix64Vector2 value3, Fix64Vector2 value4, FP amount)
        {
            return new Fix64Vector2(
                Fix64Math.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount),
                Fix64Math.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount));
        }

        public static void CatmullRom(ref Fix64Vector2 value1, ref Fix64Vector2 value2, ref Fix64Vector2 value3, ref Fix64Vector2 value4,
                                        FP amount, out Fix64Vector2 result)
        {
            result = new Fix64Vector2(
                Fix64Math.CatmullRom(value1.X, value2.X, value3.X, value4.X, amount),
                Fix64Math.CatmullRom(value1.Y, value2.Y, value3.Y, value4.Y, amount));
        }

        public static Fix64Vector2 Clamp(Fix64Vector2 value1, Fix64Vector2 min, Fix64Vector2 max)
        {
            return new Fix64Vector2(
                Fix64Math.Clamp(value1.X, min.X, max.X),
                Fix64Math.Clamp(value1.Y, min.Y, max.Y));
        }

        public static void Clamp(ref Fix64Vector2 value1, ref Fix64Vector2 min, ref Fix64Vector2 max, out Fix64Vector2 result)
        {
            result = new Fix64Vector2(
                Fix64Math.Clamp(value1.X, min.X, max.X),
                Fix64Math.Clamp(value1.Y, min.Y, max.Y));
        }

        /// <summary>
        /// Returns FP precison distanve between two vectors
        /// </summary>
        /// <param name="value1">
        /// A <see cref="Fix64Vector2"/>
        /// </param>
        /// <param name="value2">
        /// A <see cref="Fix64Vector2"/>
        /// </param>
        /// <returns>
        /// A <see cref="System.Single"/>
        /// </returns>
        public static FP Distance(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            FP result;
            DistanceSquared(ref value1, ref value2, out result);
            return (FP)FP.Sqrt(result);
        }


        public static void Distance(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out FP result)
        {
            DistanceSquared(ref value1, ref value2, out result);
            result = (FP)FP.Sqrt(result);
        }

        public static FP DistanceSquared(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            FP result;
            DistanceSquared(ref value1, ref value2, out result);
            return result;
        }

        public static void DistanceSquared(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out FP result)
        {
            result = (value1.X - value2.X) * (value1.X - value2.X) + (value1.Y - value2.Y) * (value1.Y - value2.Y);
        }

        /// <summary>
        /// Devide first vector with the secund vector
        /// </summary>
        /// <param name="value1">
        /// A <see cref="Fix64Vector2"/>
        /// </param>
        /// <param name="value2">
        /// A <see cref="Fix64Vector2"/>
        /// </param>
        /// <returns>
        /// A <see cref="Fix64Vector2"/>
        /// </returns>
        public static Fix64Vector2 Divide(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            value1.X /= value2.X;
            value1.Y /= value2.Y;
            return value1;
        }

        public static void Divide(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out Fix64Vector2 result)
        {
            result.X = value1.X / value2.X;
            result.Y = value1.Y / value2.Y;
        }

        public static Fix64Vector2 Divide(Fix64Vector2 value1, FP divider)
        {
            FP factor = 1 / divider;
            value1.X *= factor;
            value1.Y *= factor;
            return value1;
        }

        public static void Divide(ref Fix64Vector2 value1, FP divider, out Fix64Vector2 result)
        {
            FP factor = 1 / divider;
            result.X = value1.X * factor;
            result.Y = value1.Y * factor;
        }

        public static FP Cross(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            return value1.X * value2.Y - value1.Y * value2.X;
        }

        public static FP Dot(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            return value1.X * value2.X + value1.Y * value2.Y;
        }

        public static void Dot(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out FP result)
        {
            result = value1.X * value2.X + value1.Y * value2.Y;
        }

        public override bool Equals(object obj)
        {
            return (obj is Fix64Vector2) ? this == ((Fix64Vector2)obj) : false;
        }

        public bool Equals(Fix64Vector2 other)
        {
            return this == other;
        }

        public override int GetHashCode()
        {
            return (int)(X + Y);
        }

        public static Fix64Vector2 Hermite(Fix64Vector2 value1, Fix64Vector2 tangent1, Fix64Vector2 value2, Fix64Vector2 tangent2, FP amount)
        {
            Fix64Vector2 result = new Fix64Vector2();
            Hermite(ref value1, ref tangent1, ref value2, ref tangent2, amount, out result);
            return result;
        }

        public static void Hermite(ref Fix64Vector2 value1, ref Fix64Vector2 tangent1, ref Fix64Vector2 value2, ref Fix64Vector2 tangent2,
                                    FP amount, out Fix64Vector2 result)
        {
            result.X = Fix64Math.Hermite(value1.X, tangent1.X, value2.X, tangent2.X, amount);
            result.Y = Fix64Math.Hermite(value1.Y, tangent1.Y, value2.Y, tangent2.Y, amount);
        }

        public FP magnitude
        {
            get
            {
                FP result;
                DistanceSquared(ref this, ref zeroVector, out result);
                return FP.Sqrt(result);
            }
        }

        public static Fix64Vector2 ClampMagnitude(Fix64Vector2 vector, FP maxLength)
        {
            return Normalize(vector) * maxLength;
        }

        public FP LengthSquared()
        {
            FP result;
            DistanceSquared(ref this, ref zeroVector, out result);
            return result;
        }

        public static Fix64Vector2 Lerp(Fix64Vector2 value1, Fix64Vector2 value2, FP amount)
        {
            amount = Fix64Math.Clamp(amount, 0, 1);

            return new Fix64Vector2(
                Fix64Math.Lerp(value1.X, value2.X, amount),
                Fix64Math.Lerp(value1.Y, value2.Y, amount));
        }

        public static Fix64Vector2 LerpUnclamped(Fix64Vector2 value1, Fix64Vector2 value2, FP amount)
        {
            return new Fix64Vector2(
                Fix64Math.Lerp(value1.X, value2.X, amount),
                Fix64Math.Lerp(value1.Y, value2.Y, amount));
        }

        public static void LerpUnclamped(ref Fix64Vector2 value1, ref Fix64Vector2 value2, FP amount, out Fix64Vector2 result)
        {
            result = new Fix64Vector2(
                Fix64Math.Lerp(value1.X, value2.X, amount),
                Fix64Math.Lerp(value1.Y, value2.Y, amount));
        }

        public static Fix64Vector2 Max(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            return new Fix64Vector2(
                Fix64Math.Max(value1.X, value2.X),
                Fix64Math.Max(value1.Y, value2.Y));
        }

        public static void Max(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out Fix64Vector2 result)
        {
            result.X = Fix64Math.Max(value1.X, value2.X);
            result.Y = Fix64Math.Max(value1.Y, value2.Y);
        }

        public static Fix64Vector2 Min(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            return new Fix64Vector2(
                Fix64Math.Min(value1.X, value2.X),
                Fix64Math.Min(value1.Y, value2.Y));
        }

        public static void Min(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out Fix64Vector2 result)
        {
            Fix64Math.Min(ref value1.X, ref value2.X, out result.X);
            Fix64Math.Min(ref value1.Y, ref value2.Y, out result.Y);
        }

        public void Scale(Fix64Vector2 other)
        {
            this.X = X * other.X;
            this.Y = Y * other.Y;
        }

        public static Fix64Vector2 Scale(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            Fix64Vector2 result;
            result.X = value1.X * value2.X;
            result.Y = value1.Y * value2.Y;

            return result;
        }

        public static Fix64Vector2 Multiply(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            value1.X *= value2.X;
            value1.Y *= value2.Y;
            return value1;
        }

        public static Fix64Vector2 Multiply(Fix64Vector2 value1, FP scaleFactor)
        {
            value1.X *= scaleFactor;
            value1.Y *= scaleFactor;
            return value1;
        }

        public static void Multiply(ref Fix64Vector2 value1, FP scaleFactor, out Fix64Vector2 result)
        {
            result.X = value1.X * scaleFactor;
            result.Y = value1.Y * scaleFactor;
        }

        public static void Multiply(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out Fix64Vector2 result)
        {
            result.X = value1.X * value2.X;
            result.Y = value1.Y * value2.Y;
        }

        public static Fix64Vector2 Negate(Fix64Vector2 value)
        {
            value.X = -value.X;
            value.Y = -value.Y;
            return value;
        }

        public static void Negate(ref Fix64Vector2 value, out Fix64Vector2 result)
        {
            result.X = -value.X;
            result.Y = -value.Y;
        }

        public void Normalize()
        {
            Normalize(ref this, out this);
        }

        public static Fix64Vector2 Normalize(Fix64Vector2 value)
        {
            Normalize(ref value, out value);
            return value;
        }

        public Fix64Vector2 normalized
        {
            get
            {
                Fix64Vector2 result;
                Fix64Vector2.Normalize(ref this, out result);

                return result;
            }
        }

        public static void Normalize(ref Fix64Vector2 value, out Fix64Vector2 result)
        {
            FP factor;
            DistanceSquared(ref value, ref zeroVector, out factor);
            factor = 1f / (FP)FP.Sqrt(factor);
            result.X = value.X * factor;
            result.Y = value.Y * factor;
        }

        public static Fix64Vector2 SmoothStep(Fix64Vector2 value1, Fix64Vector2 value2, FP amount)
        {
            return new Fix64Vector2(
                Fix64Math.SmoothStep(value1.X, value2.X, amount),
                Fix64Math.SmoothStep(value1.Y, value2.Y, amount));
        }

        public static void SmoothStep(ref Fix64Vector2 value1, ref Fix64Vector2 value2, FP amount, out Fix64Vector2 result)
        {
            result = new Fix64Vector2(
                Fix64Math.SmoothStep(value1.X, value2.X, amount),
                Fix64Math.SmoothStep(value1.Y, value2.Y, amount));
        }

        public static Fix64Vector2 Subtract(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            value1.X -= value2.X;
            value1.Y -= value2.Y;
            return value1;
        }

        public static void Subtract(ref Fix64Vector2 value1, ref Fix64Vector2 value2, out Fix64Vector2 result)
        {
            FP.FastSub(value1.X, value2.X, out result.X);
            FP.FastSub(value1.Y, value2.Y, out result.Y);
        }

        public static FP Angle(Fix64Vector2 a, Fix64Vector2 b)
        {
            return FP.Acos(a.normalized * b.normalized) * FP.Rad2Deg;
        }

        public Fix64Vector3 ToFix64Vector3()
        {
            return new Fix64Vector3(this.X, this.Y, 0);
        }

        // public Vector2 ToVector2()
        // {
        //     return new Vector2(this.X.AsFloat(), this.Y.AsFloat());
        // }

        // public Vector3 ToVector3()
        // {
        //     return new Vector3(this.X.AsFloat(), this.Y.AsFloat(), 0);
        // }

        public static Fix64Vector2 Transform(Fix64Vector2 position, Fix64Matrix matrix)
        {
            Transform(ref position, ref matrix, out position);
            return position;
        }

        public static void Transform(ref Fix64Vector2 position, ref Fix64Matrix matrix, out Fix64Vector2 result)
        {
            result = new Fix64Vector2((position.X * matrix.M11) + (position.Y * matrix.M21) + matrix.M41,
            (position.X * matrix.M12) + (position.Y * matrix.M22) + matrix.M42);
        }

        public static void Transform(Fix64Vector2[] sourceArray, ref Fix64Matrix matrix, Fix64Vector2[] destinationArray)
        {
            throw new NotImplementedException();
        }

        public static void Transform(Fix64Vector2[] sourceArray, int sourceIndex, ref Fix64Matrix matrix,
                                        Fix64Vector2[] destinationArray, int destinationIndex, int length)
        {
            throw new NotImplementedException();
        }

        public static Fix64Vector2 TransformNormal(Fix64Vector2 normal, Fix64Matrix matrix)
        {
            TransformNormal(ref normal, ref matrix, out normal);
            return normal;
        }

        public static void TransformNormal(ref Fix64Vector2 normal, ref Fix64Matrix matrix, out Fix64Vector2 result)
        {
            result = new Fix64Vector2((normal.X * matrix.M11) + (normal.Y * matrix.M21),
                                    (normal.X * matrix.M12) + (normal.Y * matrix.M22));
        }

        public static void TransformNormal(Fix64Vector2[] sourceArray, ref Fix64Matrix matrix, Fix64Vector2[] destinationArray)
        {
            throw new NotImplementedException();
        }

        public static void TransformNormal(Fix64Vector2[] sourceArray, int sourceIndex, ref Fix64Matrix matrix,
                                            Fix64Vector2[] destinationArray, int destinationIndex, int length)
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return $"({X.ToString()}, {Y.ToString()})";
        }

        #endregion Public Methods

        #region Operators

        public static Fix64Vector2 operator -(Fix64Vector2 value)
        {
            value.X = -value.X;
            value.Y = -value.Y;
            return value;
        }


        public static bool operator ==(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            return value1.X == value2.X && value1.Y == value2.Y;
        }


        public static bool operator !=(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            return value1.X != value2.X || value1.Y != value2.Y;
        }


        public static Fix64Vector2 operator +(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            value1.X += value2.X;
            value1.Y += value2.Y;
            return value1;
        }


        public static Fix64Vector2 operator -(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            value1.X -= value2.X;
            value1.Y -= value2.Y;
            return value1;
        }


        public static FP operator *(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            return Fix64Vector2.Dot(value1, value2);
        }


        public static Fix64Vector2 operator *(Fix64Vector2 value, FP scaleFactor)
        {
            value.X *= scaleFactor;
            value.Y *= scaleFactor;
            return value;
        }


        public static Fix64Vector2 operator *(FP scaleFactor, Fix64Vector2 value)
        {
            value.X *= scaleFactor;
            value.Y *= scaleFactor;
            return value;
        }


        public static Fix64Vector2 operator /(Fix64Vector2 value1, Fix64Vector2 value2)
        {
            value1.X /= value2.X;
            value1.Y /= value2.Y;
            return value1;
        }


        public static Fix64Vector2 operator /(Fix64Vector2 value1, FP divider)
        {
            FP factor = 1 / divider;
            value1.X *= factor;
            value1.Y *= factor;
            return value1;
        }

        #endregion Operators
    }
}