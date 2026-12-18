/* Copyright (C) <2009-2011> <Thorben Linneweber, Jitter Physics>
* 
*  This software is provided 'as-is', without any express or implied
*  warranty.  In no event will the authors be held liable for any damages
*  arising from the use of this software.
*
*  Permission is granted to anyone to use this software for any purpose,
*  including commercial applications, and to alter it and redistribute it
*  freely, subject to the following restrictions:
*
*  1. The origin of this software must not be misrepresented; you must not
*      claim that you wrote the original software. If you use this software
*      in a product, an acknowledgment in the product documentation would be
*      appreciated but is not required.
*  2. Altered source versions must be plainly marked as such, and must not be
*      misrepresented as being the original software.
*  3. This notice may not be removed or altered from any source distribution. 
*/

using System;

namespace Microsoft.MathLibs.Math
{
    /// <summary>
    /// A vector structure.
    /// </summary>
    [Serializable]
    public struct Fix64Vector3
    {

        private static FP ZeroEpsilonSq = Fix64Math.Epsilon;
        internal static Fix64Vector3 InternalZero;
        internal static Fix64Vector3 Arbitrary;

        /// <summary>The X component of the vector.</summary>
        public FP X;
        /// <summary>The Y component of the vector.</summary>
        public FP Y;
        /// <summary>The Z component of the vector.</summary>
        public FP Z;

        #region Static readonly variables
        /// <summary>
        /// A vector with components (0,0,0);
        /// </summary>
        public static readonly Fix64Vector3 Zero;
        /// <summary>
        /// A vector with components (-1,0,0);
        /// </summary>
        public static readonly Fix64Vector3 Left;
        /// <summary>
        /// A vector with components (1,0,0);
        /// </summary>
        public static readonly Fix64Vector3 Right;
        /// <summary>
        /// A vector with components (0,1,0);
        /// </summary>
        public static readonly Fix64Vector3 Up;
        /// <summary>
        /// A vector with components (0,-1,0);
        /// </summary>
        public static readonly Fix64Vector3 Down;
        /// <summary>
        /// A vector with components (0,0,-1);
        /// </summary>
        public static readonly Fix64Vector3 Back;
        /// <summary>
        /// A vector with components (0,0,1);
        /// </summary>
        public static readonly Fix64Vector3 Forward;
        /// <summary>
        /// A vector with components (1,1,1);
        /// </summary>
        public static readonly Fix64Vector3 One;
        /// <summary>
        /// A vector with components 
        /// (FP.MinValue,FP.MinValue,FP.MinValue);
        /// </summary>
        public static readonly Fix64Vector3 MinValue;
        /// <summary>
        /// A vector with components 
        /// (FP.MaxValue,FP.MaxValue,FP.MaxValue);
        /// </summary>
        public static readonly Fix64Vector3 MaxValue;
        #endregion

        #region Private static constructor
        static Fix64Vector3()
        {
            One = new Fix64Vector3(1, 1, 1);
            Zero = new Fix64Vector3(0, 0, 0);
            Left = new Fix64Vector3(-1, 0, 0);
            Right = new Fix64Vector3(1, 0, 0);
            Up = new Fix64Vector3(0, 1, 0);
            Down = new Fix64Vector3(0, -1, 0);
            Back = new Fix64Vector3(0, 0, -1);
            Forward = new Fix64Vector3(0, 0, 1);
            MinValue = new Fix64Vector3(FP.MinValue);
            MaxValue = new Fix64Vector3(FP.MaxValue);
            Arbitrary = new Fix64Vector3(1, 1, 1);
            InternalZero = Zero;
        }
        #endregion

        public static Fix64Vector3 Abs(Fix64Vector3 other) {
            return new Fix64Vector3(FP.Abs(other.X), FP.Abs(other.Y), FP.Abs(other.Z));
        }

        /// <summary>
        /// Gets the squared length of the vector.
        /// </summary>
        /// <returns>Returns the squared length of the vector.</returns>
        public FP sqrMagnitude {
            get { 
                return (((this.X * this.X) + (this.Y * this.Y)) + (this.Z * this.Z));
            }
        }

        /// <summary>
        /// Gets the length of the vector.
        /// </summary>
        /// <returns>Returns the length of the vector.</returns>
        public FP magnitude {
            get {
                FP num = ((this.X * this.X) + (this.Y * this.Y)) + (this.Z * this.Z);
                return FP.Sqrt(num);
            }
        }

        public static Fix64Vector3 ClampMagnitude(Fix64Vector3 vector, FP maxLength) {
            return Normalize(vector) * maxLength;
        }

        /// <summary>
        /// Gets a normalized version of the vector.
        /// </summary>
        /// <returns>Returns a normalized version of the vector.</returns>
        public Fix64Vector3 normalized {
            get {
                Fix64Vector3 result = new Fix64Vector3(this.X, this.Y, this.Z);
                result.Normalize();

                return result;
            }
        }

        /// <summary>
        /// Constructor initializing a new instance of the structure
        /// </summary>
        /// <param name="x">The X component of the vector.</param>
        /// <param name="y">The Y component of the vector.</param>
        /// <param name="z">The Z component of the vector.</param>

        public Fix64Vector3(int x,int y,int z)
        {
            this.X = (FP)x;
            this.Y = (FP)y;
            this.Z = (FP)z;
        }

        public Fix64Vector3(FP x, FP y, FP z)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
        }

        // public Fix64Vector3(Vector3 vec)
        // {
        //     this.X = vec.x;
        //     this.Y = vec.y;
        //     this.Z = vec.z;
        // }

        // public Fix64Vector3(Vector2 vec)
        // {
        //     this.X = vec.x;
        //     this.Y = vec.y;
        //     this.Z = 0.0f;
        // }

        /// <summary>
        /// Multiplies each component of the vector by the same components of the provided vector.
        /// </summary>
        public void Scale(Fix64Vector3 other) {
            this.X = X * other.X;
            this.Y = Y * other.Y;
            this.Z = Z * other.Z;
        }

        /// <summary>
        /// Sets all vector component to specific values.
        /// </summary>
        /// <param name="x">The X component of the vector.</param>
        /// <param name="y">The Y component of the vector.</param>
        /// <param name="z">The Z component of the vector.</param>
        public void Set(FP x, FP y, FP z)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
        }

        /// <summary>
        /// Constructor initializing a new instance of the structure
        /// </summary>
        /// <param name="xyz">All components of the vector are set to xyz</param>
        public Fix64Vector3(FP xyz)
        {
            this.X = xyz;
            this.Y = xyz;
            this.Z = xyz;
        }

        public static Fix64Vector3 Lerp(Fix64Vector3 from, Fix64Vector3 to, FP percent) {
            return from + (to - from) * percent;
        }

        /// <summary>
        /// Builds a string from the JVector.
        /// </summary>
        /// <returns>A string containing all three components.</returns>
        #region public override string ToString()
        public override string ToString() {
            return string.Format("({0:f1}, {1:f1}, {2:f1})", X.AsFloat(), Y.AsFloat(), Z.AsFloat());
        }
        #endregion

        /// <summary>
        /// Tests if an object is equal to this vector.
        /// </summary>
        /// <param name="obj">The object to test.</param>
        /// <returns>Returns true if they are euqal, otherwise false.</returns>
        #region public override bool Equals(object obj)
        public override bool Equals(object obj)
        {
            if (!(obj is Fix64Vector3)) return false;
            Fix64Vector3 other = (Fix64Vector3)obj;

            return (((X == other.X) && (Y == other.Y)) && (Z == other.Z));
        }
        #endregion

        /// <summary>
        /// Multiplies each component of the vector by the same components of the provided vector.
        /// </summary>
        public static Fix64Vector3 Scale(Fix64Vector3 vecA, Fix64Vector3 vecB) {
            Fix64Vector3 result;
            result.X = vecA.X * vecB.X;
            result.Y = vecA.Y * vecB.Y;
            result.Z = vecA.Z * vecB.Z;

            return result;
        }

        /// <summary>
        /// Tests if two JVector are equal.
        /// </summary>
        /// <param name="value1">The first value.</param>
        /// <param name="value2">The second value.</param>
        /// <returns>Returns true if both values are equal, otherwise false.</returns>
        #region public static bool operator ==(JVector value1, JVector value2)
        public static bool operator ==(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            return (((value1.X == value2.X) && (value1.Y == value2.Y)) && (value1.Z == value2.Z));
        }
        #endregion

        /// <summary>
        /// Tests if two JVector are not equal.
        /// </summary>
        /// <param name="value1">The first value.</param>
        /// <param name="value2">The second value.</param>
        /// <returns>Returns false if both values are equal, otherwise true.</returns>
        #region public static bool operator !=(JVector value1, JVector value2)
        public static bool operator !=(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            if ((value1.X == value2.X) && (value1.Y == value2.Y))
            {
                return (value1.Z != value2.Z);
            }
            return true;
        }
        #endregion

        /// <summary>
        /// Gets a vector with the minimum x,y and z values of both vectors.
        /// </summary>
        /// <param name="value1">The first value.</param>
        /// <param name="value2">The second value.</param>
        /// <returns>A vector with the minimum x,y and z values of both vectors.</returns>
        #region public static JVector Min(JVector value1, JVector value2)

        public static Fix64Vector3 Min(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            Fix64Vector3 result;
            Fix64Vector3.Min(ref value1, ref value2, out result);
            return result;
        }

        /// <summary>
        /// Gets a vector with the minimum x,y and z values of both vectors.
        /// </summary>
        /// <param name="value1">The first value.</param>
        /// <param name="value2">The second value.</param>
        /// <param name="result">A vector with the minimum x,y and z values of both vectors.</param>
        public static void Min(ref Fix64Vector3 value1, ref Fix64Vector3 value2, out Fix64Vector3 result)
        {
            result.X = (value1.X < value2.X) ? value1.X : value2.X;
            result.Y = (value1.Y < value2.Y) ? value1.Y : value2.Y;
            result.Z = (value1.Z < value2.Z) ? value1.Z : value2.Z;
        }
        #endregion

        /// <summary>
        /// Gets a vector with the maximum x,y and z values of both vectors.
        /// </summary>
        /// <param name="value1">The first value.</param>
        /// <param name="value2">The second value.</param>
        /// <returns>A vector with the maximum x,y and z values of both vectors.</returns>
        #region public static JVector Max(JVector value1, JVector value2)
        public static Fix64Vector3 Max(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            Fix64Vector3 result;
            Fix64Vector3.Max(ref value1, ref value2, out result);
            return result;
        }
    
        public static FP Distance(Fix64Vector3 v1, Fix64Vector3 v2) {
            return FP.Sqrt ((v1.X - v2.X) * (v1.X - v2.X) + (v1.Y - v2.Y) * (v1.Y - v2.Y) + (v1.Z - v2.Z) * (v1.Z - v2.Z));
        }

        /// <summary>
        /// Gets a vector with the maximum x,y and z values of both vectors.
        /// </summary>
        /// <param name="value1">The first value.</param>
        /// <param name="value2">The second value.</param>
        /// <param name="result">A vector with the maximum x,y and z values of both vectors.</param>
        public static void Max(ref Fix64Vector3 value1, ref Fix64Vector3 value2, out Fix64Vector3 result)
        {
            result.X = (value1.X > value2.X) ? value1.X : value2.X;
            result.Y = (value1.Y > value2.Y) ? value1.Y : value2.Y;
            result.Z = (value1.Z > value2.Z) ? value1.Z : value2.Z;
        }
        #endregion

        /// <summary>
        /// Sets the length of the vector to zero.
        /// </summary>
        #region public void MakeZero()
        public void MakeZero()
        {
            X = FP.Zero;
            Y = FP.Zero;
            Z = FP.Zero;
        }
        #endregion

        /// <summary>
        /// Checks if the length of the vector is zero.
        /// </summary>
        /// <returns>Returns true if the vector is zero, otherwise false.</returns>
        #region public bool IsZero()
        public bool IsZero()
        {
            return (this.sqrMagnitude == FP.Zero);
        }

        /// <summary>
        /// Checks if the length of the vector is nearly zero.
        /// </summary>
        /// <returns>Returns true if the vector is nearly zero, otherwise false.</returns>
        public bool IsNearlyZero()
        {
            return (this.sqrMagnitude < ZeroEpsilonSq);
        }
        #endregion

        // public Vector3 ToVector3(){
        //     return new Vector3(this.X.AsFloat(), this.Y.AsFloat(), this.Z.AsFloat());
        // }

        /// <summary>
        /// Transforms a vector by the given matrix.
        /// </summary>
        /// <param name="position">The vector to transform.</param>
        /// <param name="matrix">The transform matrix.</param>
        /// <returns>The transformed vector.</returns>
        #region public static JVector Transform(JVector position, JMatrix matrix)
        public static Fix64Vector3 Transform(Fix64Vector3 position, Fix64Matrix matrix)
        {
            Fix64Vector3 result;
            Fix64Vector3.Transform(ref position, ref matrix, out result);
            return result;
        }

        /// <summary>
        /// Transforms a vector by the given matrix.
        /// </summary>
        /// <param name="position">The vector to transform.</param>
        /// <param name="matrix">The transform matrix.</param>
        /// <param name="result">The transformed vector.</param>
        public static void Transform(ref Fix64Vector3 position, ref Fix64Matrix matrix, out Fix64Vector3 result)
        {
            FP num0 = ((position.X * matrix.M11) + (position.Y * matrix.M21)) + (position.Z * matrix.M31);
            FP num1 = ((position.X * matrix.M12) + (position.Y * matrix.M22)) + (position.Z * matrix.M32);
            FP num2 = ((position.X * matrix.M13) + (position.Y * matrix.M23)) + (position.Z * matrix.M33);

            result.X = num0;
            result.Y = num1;
            result.Z = num2;
        }

        /// <summary>
        /// Transforms a vector by the transposed of the given Matrix.
        /// </summary>
        /// <param name="position">The vector to transform.</param>
        /// <param name="matrix">The transform matrix.</param>
        /// <param name="result">The transformed vector.</param>
        public static void TransposedTransform(ref Fix64Vector3 position, ref Fix64Matrix matrix, out Fix64Vector3 result)
        {
            FP num0 = ((position.X * matrix.M11) + (position.Y * matrix.M12)) + (position.Z * matrix.M13);
            FP num1 = ((position.X * matrix.M21) + (position.Y * matrix.M22)) + (position.Z * matrix.M23);
            FP num2 = ((position.X * matrix.M31) + (position.Y * matrix.M32)) + (position.Z * matrix.M33);

            result.X = num0;
            result.Y = num1;
            result.Z = num2;
        }
        #endregion

        /// <summary>
        /// Calculates the dot product of two vectors.
        /// </summary>
        /// <param name="vector1">The first vector.</param>
        /// <param name="vector2">The second vector.</param>
        /// <returns>Returns the dot product of both vectors.</returns>
        #region public static FP Dot(JVector vector1, JVector vector2)
        public static FP Dot(Fix64Vector3 vector1, Fix64Vector3 vector2)
        {
            return Fix64Vector3.Dot(ref vector1, ref vector2);
        }


        /// <summary>
        /// Calculates the dot product of both vectors.
        /// </summary>
        /// <param name="vector1">The first vector.</param>
        /// <param name="vector2">The second vector.</param>
        /// <returns>Returns the dot product of both vectors.</returns>
        public static FP Dot(ref Fix64Vector3 vector1, ref Fix64Vector3 vector2)
        {
            return ((vector1.X * vector2.X) + (vector1.Y * vector2.Y)) + (vector1.Z * vector2.Z);
        }
        #endregion

        /// <summary>
        /// Adds two vectors.
        /// </summary>
        /// <param name="value1">The first vector.</param>
        /// <param name="value2">The second vector.</param>
        /// <returns>The sum of both vectors.</returns>
        #region public static void Add(JVector value1, JVector value2)
        public static Fix64Vector3 Add(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            Fix64Vector3 result;
            Fix64Vector3.Add(ref value1, ref value2, out result);
            return result;
        }

        /// <summary>
        /// Adds to vectors.
        /// </summary>
        /// <param name="value1">The first vector.</param>
        /// <param name="value2">The second vector.</param>
        /// <param name="result">The sum of both vectors.</param>
        public static void Add(ref Fix64Vector3 value1, ref Fix64Vector3 value2, out Fix64Vector3 result)
        {
            FP num0 = value1.X + value2.X;
            FP num1 = value1.Y + value2.Y;
            FP num2 = value1.Z + value2.Z;

            result.X = num0;
            result.Y = num1;
            result.Z = num2;
        }
        #endregion

        /// <summary>
        /// Divides a vector by a factor.
        /// </summary>
        /// <param name="value1">The vector to divide.</param>
        /// <param name="scaleFactor">The scale factor.</param>
        /// <returns>Returns the scaled vector.</returns>
        public static Fix64Vector3 Divide(Fix64Vector3 value1, FP scaleFactor) {
            Fix64Vector3 result;
            Fix64Vector3.Divide(ref value1, scaleFactor, out result);
            return result;
        }

        /// <summary>
        /// Divides a vector by a factor.
        /// </summary>
        /// <param name="value1">The vector to divide.</param>
        /// <param name="scaleFactor">The scale factor.</param>
        /// <param name="result">Returns the scaled vector.</param>
        public static void Divide(ref Fix64Vector3 value1, FP scaleFactor, out Fix64Vector3 result) {
            result.X = value1.X / scaleFactor;
            result.Y = value1.Y / scaleFactor;
            result.Z = value1.Z / scaleFactor;
        }

        /// <summary>
        /// Subtracts two vectors.
        /// </summary>
        /// <param name="value1">The first vector.</param>
        /// <param name="value2">The second vector.</param>
        /// <returns>The difference of both vectors.</returns>
        #region public static JVector Subtract(JVector value1, JVector value2)
        public static Fix64Vector3 Subtract(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            Fix64Vector3 result;
            Fix64Vector3.Subtract(ref value1, ref value2, out result);
            return result;
        }

        /// <summary>
        /// Subtracts to vectors.
        /// </summary>
        /// <param name="value1">The first vector.</param>
        /// <param name="value2">The second vector.</param>
        /// <param name="result">The difference of both vectors.</param>
        public static void Subtract(ref Fix64Vector3 value1, ref Fix64Vector3 value2, out Fix64Vector3 result)
        {
            FP num0 = value1.X - value2.X;
            FP num1 = value1.Y - value2.Y;
            FP num2 = value1.Z - value2.Z;

            result.X = num0;
            result.Y = num1;
            result.Z = num2;
        }
        #endregion

        /// <summary>
        /// The cross product of two vectors.
        /// </summary>
        /// <param name="vector1">The first vector.</param>
        /// <param name="vector2">The second vector.</param>
        /// <returns>The cross product of both vectors.</returns>
        #region public static JVector Cross(JVector vector1, JVector vector2)
        public static Fix64Vector3 Cross(Fix64Vector3 vector1, Fix64Vector3 vector2)
        {
            Fix64Vector3 result;
            Fix64Vector3.Cross(ref vector1, ref vector2, out result);
            return result;
        }

        /// <summary>
        /// The cross product of two vectors.
        /// </summary>
        /// <param name="vector1">The first vector.</param>
        /// <param name="vector2">The second vector.</param>
        /// <param name="result">The cross product of both vectors.</param>
        public static void Cross(ref Fix64Vector3 vector1, ref Fix64Vector3 vector2, out Fix64Vector3 result)
        {
            FP num3 = (vector1.Y * vector2.Z) - (vector1.Z * vector2.Y);
            FP num2 = (vector1.Z * vector2.X) - (vector1.X * vector2.Z);
            FP num = (vector1.X * vector2.Y) - (vector1.Y * vector2.X);
            result.X = num3;
            result.Y = num2;
            result.Z = num;
        }
        #endregion

        /// <summary>
        /// Gets the hashcode of the vector.
        /// </summary>
        /// <returns>Returns the hashcode of the vector.</returns>
        #region public override int GetHashCode()
        public override int GetHashCode()
        {
            return X.GetHashCode() ^ Y.GetHashCode() ^ Z.GetHashCode();
        }
        #endregion

        /// <summary>
        /// Inverses the direction of the vector.
        /// </summary>
        #region public static JVector Negate(JVector value)
        public void Negate()
        {
            this.X = -this.X;
            this.Y = -this.Y;
            this.Z = -this.Z;
        }

        /// <summary>
        /// Inverses the direction of a vector.
        /// </summary>
        /// <param name="value">The vector to inverse.</param>
        /// <returns>The negated vector.</returns>
        public static Fix64Vector3 Negate(Fix64Vector3 value)
        {
            Fix64Vector3 result;
            Fix64Vector3.Negate(ref value,out result);
            return result;
        }

        /// <summary>
        /// Inverses the direction of a vector.
        /// </summary>
        /// <param name="value">The vector to inverse.</param>
        /// <param name="result">The negated vector.</param>
        public static void Negate(ref Fix64Vector3 value, out Fix64Vector3 result)
        {
            FP num0 = -value.X;
            FP num1 = -value.Y;
            FP num2 = -value.Z;

            result.X = num0;
            result.Y = num1;
            result.Z = num2;
        }
        #endregion

        /// <summary>
        /// Normalizes the given vector.
        /// </summary>
        /// <param name="value">The vector which should be normalized.</param>
        /// <returns>A normalized vector.</returns>
        #region public static JVector Normalize(JVector value)
        public static Fix64Vector3 Normalize(Fix64Vector3 value)
        {
            Fix64Vector3 result;
            Fix64Vector3.Normalize(ref value, out result);
            return result;
        }

        /// <summary>
        /// Normalizes this vector.
        /// </summary>
        public void Normalize()
        {
            FP num2 = ((this.X * this.X) + (this.Y * this.Y)) + (this.Z * this.Z);
            FP num = FP.One / FP.Sqrt(num2);
            this.X *= num;
            this.Y *= num;
            this.Z *= num;
        }

        /// <summary>
        /// Normalizes the given vector.
        /// </summary>
        /// <param name="value">The vector which should be normalized.</param>
        /// <param name="result">A normalized vector.</param>
        public static void Normalize(ref Fix64Vector3 value, out Fix64Vector3 result)
        {
            FP num2 = ((value.X * value.X) + (value.Y * value.Y)) + (value.Z * value.Z);
            FP num = FP.One / FP.Sqrt(num2);
            result.X = value.X * num;
            result.Y = value.Y * num;
            result.Z = value.Z * num;
        }
        #endregion

        #region public static void Swap(ref JVector vector1, ref JVector vector2)

        /// <summary>
        /// Swaps the components of both vectors.
        /// </summary>
        /// <param name="vector1">The first vector to swap with the second.</param>
        /// <param name="vector2">The second vector to swap with the first.</param>
        public static void Swap(ref Fix64Vector3 vector1, ref Fix64Vector3 vector2)
        {
            FP temp;

            temp = vector1.X;
            vector1.X = vector2.X;
            vector2.X = temp;

            temp = vector1.Y;
            vector1.Y = vector2.Y;
            vector2.Y = temp;

            temp = vector1.Z;
            vector1.Z = vector2.Z;
            vector2.Z = temp;
        }
        #endregion

        /// <summary>
        /// Multiply a vector with a factor.
        /// </summary>
        /// <param name="value1">The vector to multiply.</param>
        /// <param name="scaleFactor">The scale factor.</param>
        /// <returns>Returns the multiplied vector.</returns>
        #region public static JVector Multiply(JVector value1, FP scaleFactor)
        public static Fix64Vector3 Multiply(Fix64Vector3 value1, FP scaleFactor)
        {
            Fix64Vector3 result;
            Fix64Vector3.Multiply(ref value1, scaleFactor, out result);
            return result;
        }

        /// <summary>
        /// Multiply a vector with a factor.
        /// </summary>
        /// <param name="value1">The vector to multiply.</param>
        /// <param name="scaleFactor">The scale factor.</param>
        /// <param name="result">Returns the multiplied vector.</param>
        public static void Multiply(ref Fix64Vector3 value1, FP scaleFactor, out Fix64Vector3 result)
        {
            result.X = value1.X * scaleFactor;
            result.Y = value1.Y * scaleFactor;
            result.Z = value1.Z * scaleFactor;
        }
        #endregion

        /// <summary>
        /// Calculates the cross product of two vectors.
        /// </summary>
        /// <param name="value1">The first vector.</param>
        /// <param name="value2">The second vector.</param>
        /// <returns>Returns the cross product of both.</returns>
        #region public static JVector operator %(JVector value1, JVector value2)
        public static Fix64Vector3 operator %(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            Fix64Vector3 result; Fix64Vector3.Cross(ref value1, ref value2, out result);
            return result;
        }
        #endregion

        /// <summary>
        /// Calculates the dot product of two vectors.
        /// </summary>
        /// <param name="value1">The first vector.</param>
        /// <param name="value2">The second vector.</param>
        /// <returns>Returns the dot product of both.</returns>
        #region public static FP operator *(JVector value1, JVector value2)
        public static FP operator *(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            return Fix64Vector3.Dot(ref value1, ref value2);
        }
        #endregion

        /// <summary>
        /// Multiplies a vector by a scale factor.
        /// </summary>
        /// <param name="value1">The vector to scale.</param>
        /// <param name="value2">The scale factor.</param>
        /// <returns>Returns the scaled vector.</returns>
        #region public static JVector operator *(JVector value1, FP value2)
        public static Fix64Vector3 operator *(Fix64Vector3 value1, FP value2)
        {
            Fix64Vector3 result;
            Fix64Vector3.Multiply(ref value1, value2,out result);
            return result;
        }
        #endregion

        /// <summary>
        /// Multiplies a vector by a scale factor.
        /// </summary>
        /// <param name="value2">The vector to scale.</param>
        /// <param name="value1">The scale factor.</param>
        /// <returns>Returns the scaled vector.</returns>
        #region public static JVector operator *(FP value1, JVector value2)
        public static Fix64Vector3 operator *(FP value1, Fix64Vector3 value2)
        {
            Fix64Vector3 result;
            Fix64Vector3.Multiply(ref value2, value1, out result);
            return result;
        }
        #endregion

        /// <summary>
        /// Subtracts two vectors.
        /// </summary>
        /// <param name="value1">The first vector.</param>
        /// <param name="value2">The second vector.</param>
        /// <returns>The difference of both vectors.</returns>
        #region public static JVector operator -(JVector value1, JVector value2)
        public static Fix64Vector3 operator -(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            Fix64Vector3 result; Fix64Vector3.Subtract(ref value1, ref value2, out result);
            return result;
        }
        #endregion

        /// <summary>
        /// Adds two vectors.
        /// </summary>
        /// <param name="value1">The first vector.</param>
        /// <param name="value2">The second vector.</param>
        /// <returns>The sum of both vectors.</returns>
        #region public static JVector operator +(JVector value1, JVector value2)
        public static Fix64Vector3 operator +(Fix64Vector3 value1, Fix64Vector3 value2)
        {
            Fix64Vector3 result; Fix64Vector3.Add(ref value1, ref value2, out result);
            return result;
        }
        #endregion

        /// <summary>
        /// Divides a vector by a factor.
        /// </summary>
        /// <param name="value1">The vector to divide.</param>
        /// <param name="scaleFactor">The scale factor.</param>
        /// <returns>Returns the scaled vector.</returns>
        public static Fix64Vector3 operator /(Fix64Vector3 value1, FP value2) {
            Fix64Vector3 result;
            Fix64Vector3.Divide(ref value1, value2, out result);
            return result;
        }

        public static FP Angle(Fix64Vector3 a, Fix64Vector3 b) {
            return FP.Acos(a.normalized * b.normalized) * FP.Rad2Deg;
        }

        public Fix64Vector2 ToFix64Vector2() {
            return new Fix64Vector2(this.X, this.Y);
        }

    }
}