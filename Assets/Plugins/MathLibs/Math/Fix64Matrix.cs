

using System;
using System.Runtime.InteropServices;

namespace Microsoft.MathLibs.Math
{
    [StructLayout(LayoutKind.Sequential)]

    public struct Fix64Matrix : IEquatable<Fix64Matrix>
    {
        #region Public Fields

        public FP M11;
        public FP M12;
        public FP M13;
        public FP M14;
        public FP M21;
        public FP M22;
        public FP M23;
        public FP M24;
        public FP M31;
        public FP M32;
        public FP M33;
        public FP M34;
        public FP M41;
        public FP M42;
        public FP M43;
        public FP M44;

        #endregion Public Fields

        #region Static Properties

        private static Fix64Matrix identity = new Fix64Matrix(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);

        public static Fix64Matrix Identity
        {
            get { return identity; }
        }

        #endregion Static Properties

        #region Public Properties

        public Fix64Vector3 Backward
        {
            get { return new Fix64Vector3(M31, M32, M33); }
            set
            {
                M31 = value.X;
                M32 = value.Y;
                M33 = value.Z;
            }
        }

        public Fix64Vector3 Down
        {
            get { return new Fix64Vector3(-M21, -M22, -M23); }
            set
            {
                M21 = -value.X;
                M22 = -value.Y;
                M23 = -value.Z;
            }
        }

        public Fix64Vector3 Forward
        {
            get { return new Fix64Vector3(-M31, -M32, -M33); }
            set
            {
                M31 = -value.X;
                M32 = -value.Y;
                M33 = -value.Z;
            }
        }

        public Fix64Vector3 Left
        {
            get { return new Fix64Vector3(-M11, -M12, -M13); }
            set
            {
                M11 = -value.X;
                M12 = -value.Y;
                M13 = -value.Z;
            }
        }

        public Fix64Vector3 Right
        {
            get { return new Fix64Vector3(M11, M12, M13); }
            set
            {
                M11 = value.X;
                M12 = value.Y;
                M13 = value.Z;
            }
        }

        public Fix64Vector3 Translation
        {
            get { return new Fix64Vector3(M41, M42, M43); }
            set
            {
                M41 = value.X;
                M42 = value.Y;
                M43 = value.Z;
            }
        }

        public Fix64Vector3 Up
        {
            get { return new Fix64Vector3(M21, M22, M23); }
            set
            {
                M21 = value.X;
                M22 = value.Y;
                M23 = value.Z;
            }
        }

        #endregion Public Properties

        #region Constructors

        /// <summary>
        /// Constructor for 4x4 Fix64Matrix
        /// </summary>
        /// <param name="m11">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m12">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m13">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m14">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m21">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m22">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m23">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m24">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m31">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m32">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m33">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m34">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m41">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m42">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m43">
        /// A <see cref="System.Single"/>
        /// </param>
        /// <param name="m44">
        /// A <see cref="System.Single"/>
        /// </param>
        public Fix64Matrix(FP m11, FP m12, FP m13, FP m14, FP m21, FP m22, FP m23, FP m24,
                        FP m31, FP m32, FP m33, FP m34, FP m41, FP m42, FP m43, FP m44)
        {
            M11 = m11;
            M12 = m12;
            M13 = m13;
            M14 = m14;
            M21 = m21;
            M22 = m22;
            M23 = m23;
            M24 = m24;
            M31 = m31;
            M32 = m32;
            M33 = m33;
            M34 = m34;
            M41 = m41;
            M42 = m42;
            M43 = m43;
            M44 = m44;
        }

        #endregion Constructors

        #region Public Static Methods

        public static Fix64Matrix CreateWorld(Fix64Vector3 position, Fix64Vector3 forward, Fix64Vector3 up)
        {
            Fix64Matrix ret;
            CreateWorld(ref position, ref forward, ref up, out ret);
            return ret;
        }

        public static void CreateWorld(ref Fix64Vector3 position, ref Fix64Vector3 forward, ref Fix64Vector3 up, out Fix64Matrix result)
        {
            Fix64Vector3 x, y, z;
            Fix64Vector3.Normalize(ref forward, out z);
            Fix64Vector3.Cross(ref forward, ref up, out x);
            Fix64Vector3.Cross(ref x, ref forward, out y);
            x.Normalize();
            y.Normalize();

            result = new Fix64Matrix();
            result.Right = x;
            result.Up = y;
            result.Forward = z;
            result.Translation = position;
            result.M44 = 1f;
        }

        /// <summary>
        /// Adds second matrix to the first.
        /// </summary>
        /// <param name="matrix1">
        /// A <see cref="Fix64Matrix"/>
        /// </param>
        /// <param name="matrix2">
        /// A <see cref="Fix64Matrix"/>
        /// </param>
        /// <returns>
        /// A <see cref="Fix64Matrix"/>
        /// </returns>
        public static Fix64Matrix Add(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            matrix1.M11 += matrix2.M11;
            matrix1.M12 += matrix2.M12;
            matrix1.M13 += matrix2.M13;
            matrix1.M14 += matrix2.M14;
            matrix1.M21 += matrix2.M21;
            matrix1.M22 += matrix2.M22;
            matrix1.M23 += matrix2.M23;
            matrix1.M24 += matrix2.M24;
            matrix1.M31 += matrix2.M31;
            matrix1.M32 += matrix2.M32;
            matrix1.M33 += matrix2.M33;
            matrix1.M34 += matrix2.M34;
            matrix1.M41 += matrix2.M41;
            matrix1.M42 += matrix2.M42;
            matrix1.M43 += matrix2.M43;
            matrix1.M44 += matrix2.M44;
            return matrix1;
        }


        /// <summary>
        /// Adds two Fix64Matrix and save to the result Fix64Matrix
        /// </summary>
        /// <param name="matrix1">
        /// A <see cref="Fix64Matrix"/>
        /// </param>
        /// <param name="matrix2">
        /// A <see cref="Fix64Matrix"/>
        /// </param>
        /// <param name="result">
        /// A <see cref="Fix64Matrix"/>
        /// </param>
        public static void Add(ref Fix64Matrix matrix1, ref Fix64Matrix matrix2, out Fix64Matrix result)
        {
            result.M11 = matrix1.M11 + matrix2.M11;
            result.M12 = matrix1.M12 + matrix2.M12;
            result.M13 = matrix1.M13 + matrix2.M13;
            result.M14 = matrix1.M14 + matrix2.M14;
            result.M21 = matrix1.M21 + matrix2.M21;
            result.M22 = matrix1.M22 + matrix2.M22;
            result.M23 = matrix1.M23 + matrix2.M23;
            result.M24 = matrix1.M24 + matrix2.M24;
            result.M31 = matrix1.M31 + matrix2.M31;
            result.M32 = matrix1.M32 + matrix2.M32;
            result.M33 = matrix1.M33 + matrix2.M33;
            result.M34 = matrix1.M34 + matrix2.M34;
            result.M41 = matrix1.M41 + matrix2.M41;
            result.M42 = matrix1.M42 + matrix2.M42;
            result.M43 = matrix1.M43 + matrix2.M43;
            result.M44 = matrix1.M44 + matrix2.M44;
        }


        public static Fix64Matrix CreateBillboard(Fix64Vector3 objectPosition, Fix64Vector3 cameraPosition,
                                                Fix64Vector3 cameraUpVector, Nullable<Fix64Vector3> cameraForwardVector)
        {
            Fix64Matrix ret;
            CreateBillboard(ref objectPosition, ref cameraPosition, ref cameraUpVector, cameraForwardVector, out ret);
            return ret;
        }

        public static void CreateBillboard(ref Fix64Vector3 objectPosition, ref Fix64Vector3 cameraPosition,
                                            ref Fix64Vector3 cameraUpVector, Fix64Vector3? cameraForwardVector, out Fix64Matrix result)
        {
            Fix64Vector3 translation = objectPosition - cameraPosition;
            Fix64Vector3 backwards, right, up;
            Fix64Vector3.Normalize(ref translation, out backwards);
            Fix64Vector3.Normalize(ref cameraUpVector, out up);
            Fix64Vector3.Cross(ref backwards, ref up, out right);
            Fix64Vector3.Cross(ref backwards, ref right, out up);
            result = Identity;
            result.Backward = backwards;
            result.Right = right;
            result.Up = up;
            result.Translation = translation;
        }

        public static Fix64Matrix CreateConstrainedBillboard(Fix64Vector3 objectPosition, Fix64Vector3 cameraPosition,
                                                        Fix64Vector3 rotateAxis, Nullable<Fix64Vector3> cameraForwardVector,
                                                        Nullable<Fix64Vector3> objectForwardVector)
        {
            throw new NotImplementedException();
        }


        public static void CreateConstrainedBillboard(ref Fix64Vector3 objectPosition, ref Fix64Vector3 cameraPosition,
                                                        ref Fix64Vector3 rotateAxis, Fix64Vector3? cameraForwardVector,
                                                        Fix64Vector3? objectForwardVector, out Fix64Matrix result)
        {
            throw new NotImplementedException();
        }


        public static Fix64Matrix CreateFromAxisAngle(Fix64Vector3 axis, FP angle)
        {
            throw new NotImplementedException();
        }


        public static void CreateFromAxisAngle(ref Fix64Vector3 axis, FP angle, out Fix64Matrix result)
        {
            throw new NotImplementedException();
        }

        public static Fix64Matrix CreateLookAt(Fix64Vector3 cameraPosition, Fix64Vector3 cameraTarget, Fix64Vector3 cameraUpVector)
        {
            Fix64Matrix ret;
            CreateLookAt(ref cameraPosition, ref cameraTarget, ref cameraUpVector, out ret);
            return ret;
        }


        public static void CreateLookAt(ref Fix64Vector3 cameraPosition, ref Fix64Vector3 cameraTarget, ref Fix64Vector3 cameraUpVector,
                                        out Fix64Matrix result)
        {
            // http://msdn.microsoft.com/en-us/library/bb205343(v=VS.85).aspx

            Fix64Vector3 vz = Fix64Vector3.Normalize(cameraPosition - cameraTarget);
            Fix64Vector3 vx = Fix64Vector3.Normalize(Fix64Vector3.Cross(cameraUpVector, vz));
            Fix64Vector3 vy = Fix64Vector3.Cross(vz, vx);
            result = Identity;
            result.M11 = vx.X;
            result.M12 = vy.X;
            result.M13 = vz.X;
            result.M21 = vx.Y;
            result.M22 = vy.Y;
            result.M23 = vz.Y;
            result.M31 = vx.Z;
            result.M32 = vy.Z;
            result.M33 = vz.Z;
            result.M41 = -Fix64Vector3.Dot(vx, cameraPosition);
            result.M42 = -Fix64Vector3.Dot(vy, cameraPosition);
            result.M43 = -Fix64Vector3.Dot(vz, cameraPosition);
        }

        public static Fix64Matrix CreateOrthographic(FP width, FP height, FP zNearPlane, FP zFarPlane)
        {
            Fix64Matrix ret;
            CreateOrthographic(width, height, zNearPlane, zFarPlane, out ret);
            return ret;
        }


        public static void CreateOrthographic(FP width, FP height, FP zNearPlane, FP zFarPlane,
                                                out Fix64Matrix result)
        {
            result.M11 = 2 / width;
            result.M12 = 0;
            result.M13 = 0;
            result.M14 = 0;
            result.M21 = 0;
            result.M22 = 2 / height;
            result.M23 = 0;
            result.M24 = 0;
            result.M31 = 0;
            result.M32 = 0;
            result.M33 = 1 / (zNearPlane - zFarPlane);
            result.M34 = 0;
            result.M41 = 0;
            result.M42 = 0;
            result.M43 = zNearPlane / (zNearPlane - zFarPlane);
            result.M44 = 1;
        }


        public static Fix64Matrix CreateOrthographicOffCenter(FP left, FP right, FP bottom, FP top,
                                                            FP zNearPlane, FP zFarPlane)
        {
            Fix64Matrix ret;
            CreateOrthographicOffCenter(left, right, bottom, top, zNearPlane, zFarPlane, out ret);
            return ret;
        }


        public static void CreateOrthographicOffCenter(FP left, FP right, FP bottom, FP top,
                                                        FP zNearPlane, FP zFarPlane, out Fix64Matrix result)
        {
            result.M11 = 2 / (right - left);
            result.M12 = 0;
            result.M13 = 0;
            result.M14 = 0;
            result.M21 = 0;
            result.M22 = 2 / (top - bottom);
            result.M23 = 0;
            result.M24 = 0;
            result.M31 = 0;
            result.M32 = 0;
            result.M33 = 1 / (zNearPlane - zFarPlane);
            result.M34 = 0;
            result.M41 = (left + right) / (left - right);
            result.M42 = (bottom + top) / (bottom - top);
            result.M43 = zNearPlane / (zNearPlane - zFarPlane);
            result.M44 = 1;
        }


        public static Fix64Matrix CreatePerspective(FP width, FP height, FP zNearPlane, FP zFarPlane)
        {
            throw new NotImplementedException();
        }


        public static void CreatePerspective(FP width, FP height, FP zNearPlane, FP zFarPlane,
                                                out Fix64Matrix result)
        {
            throw new NotImplementedException();
        }


        public static Fix64Matrix CreatePerspectiveFieldOfView(FP fieldOfView, FP aspectRatio, FP nearPlaneDistance,
                                                            FP farPlaneDistance)
        {
            Fix64Matrix ret;
            CreatePerspectiveFieldOfView(fieldOfView, aspectRatio, nearPlaneDistance, farPlaneDistance, out ret);
            return ret;
        }


        public static void CreatePerspectiveFieldOfView(FP fieldOfView, FP aspectRatio, FP nearPlaneDistance,
                                                        FP farPlaneDistance, out Fix64Matrix result)
        {
            // http://msdn.microsoft.com/en-us/library/bb205351(v=VS.85).aspx
            // http://msdn.microsoft.com/en-us/library/bb195665.aspx

            result = new Fix64Matrix(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

            if (fieldOfView < 0 || fieldOfView > 3.14159262f)
                throw new ArgumentOutOfRangeException("fieldOfView",
                                                        "fieldOfView takes a value between 0 and Pi (180 degrees) in radians.");

            if (nearPlaneDistance <= 0.0f)
                throw new ArgumentOutOfRangeException("nearPlaneDistance",
                                                        "You should specify positive value for nearPlaneDistance.");

            if (farPlaneDistance <= 0.0f)
                throw new ArgumentOutOfRangeException("farPlaneDistance",
                                                        "You should specify positive value for farPlaneDistance.");

            if (farPlaneDistance <= nearPlaneDistance)
                throw new ArgumentOutOfRangeException("nearPlaneDistance",
                                                        "Near plane distance is larger than Far plane distance. Near plane distance must be smaller than Far plane distance.");

            FP yscale = new FP(1) / Fix64Math.Tan(fieldOfView / 2);
            FP xscale = yscale / aspectRatio;

            result.M11 = xscale;
            result.M22 = yscale;
            result.M33 = farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
            result.M34 = -1;
            result.M43 = nearPlaneDistance * farPlaneDistance / (nearPlaneDistance - farPlaneDistance);
        }


        public static Fix64Matrix CreatePerspectiveOffCenter(FP left, FP right, FP bottom, FP top,
                                                        FP zNearPlane, FP zFarPlane)
        {
            throw new NotImplementedException();
        }


        public static void CreatePerspectiveOffCenter(FP left, FP right, FP bottom, FP top,
                                                        FP nearPlaneDistance, FP farPlaneDistance, out Fix64Matrix result)
        {
            throw new NotImplementedException();
        }


        public static Fix64Matrix CreateRotationX(FP radians)
        {
            Fix64Matrix returnMatrix = Identity;

            returnMatrix.M22 = Fix64Math.Cos(radians);
            returnMatrix.M23 = Fix64Math.Sin(radians);
            returnMatrix.M32 = -returnMatrix.M23;
            returnMatrix.M33 = returnMatrix.M22;

            return returnMatrix;
        }


        public static void CreateRotationX(FP radians, out Fix64Matrix result)
        {
            result = Identity;

            result.M22 = Fix64Math.Cos(radians);
            result.M23 = Fix64Math.Sin(radians);
            result.M32 = -result.M23;
            result.M33 = result.M22;
        }


        public static Fix64Matrix CreateRotationY(FP radians)
        {
            Fix64Matrix returnMatrix = Identity;

            returnMatrix.M11 = Fix64Math.Cos(radians);
            returnMatrix.M13 = Fix64Math.Sin(radians);
            returnMatrix.M31 = -returnMatrix.M13;
            returnMatrix.M33 = returnMatrix.M11;

            return returnMatrix;
        }


        public static void CreateRotationY(FP radians, out Fix64Matrix result)
        {
            result = Identity;

            result.M11 = Fix64Math.Cos(radians);
            result.M13 = Fix64Math.Sin(radians);
            result.M31 = -result.M13;
            result.M33 = result.M11;
        }


        public static Fix64Matrix CreateRotationZ(FP radians)
        {
            Fix64Matrix returnMatrix = Identity;

            returnMatrix.M11 = Fix64Math.Cos(radians);
            returnMatrix.M12 = Fix64Math.Sin(radians);
            returnMatrix.M21 = -returnMatrix.M12;
            returnMatrix.M22 = returnMatrix.M11;

            return returnMatrix;
        }


        public static void CreateRotationZ(FP radians, out Fix64Matrix result)
        {
            result = Identity;

            result.M11 = Fix64Math.Cos(radians);
            result.M12 = Fix64Math.Sin(radians);
            result.M21 = -result.M12;
            result.M22 = result.M11;
        }


        public static Fix64Matrix CreateScale(FP scale)
        {
            Fix64Matrix returnMatrix = Identity;

            returnMatrix.M11 = scale;
            returnMatrix.M22 = scale;
            returnMatrix.M33 = scale;

            return returnMatrix;
        }


        public static void CreateScale(FP scale, out Fix64Matrix result)
        {
            result = Identity;

            result.M11 = scale;
            result.M22 = scale;
            result.M33 = scale;
        }


        public static Fix64Matrix CreateScale(FP xScale, FP yScale, FP zScale)
        {
            Fix64Matrix returnMatrix = Identity;

            returnMatrix.M11 = xScale;
            returnMatrix.M22 = yScale;
            returnMatrix.M33 = zScale;

            return returnMatrix;
        }


        public static void CreateScale(FP xScale, FP yScale, FP zScale, out Fix64Matrix result)
        {
            result = Identity;

            result.M11 = xScale;
            result.M22 = yScale;
            result.M33 = zScale;
        }


        public static Fix64Matrix CreateScale(Fix64Vector3 scales)
        {
            Fix64Matrix returnMatrix = Identity;

            returnMatrix.M11 = scales.X;
            returnMatrix.M22 = scales.Y;
            returnMatrix.M33 = scales.Z;

            return returnMatrix;
        }


        public static void CreateScale(ref Fix64Vector3 scales, out Fix64Matrix result)
        {
            result = Identity;

            result.M11 = scales.X;
            result.M22 = scales.Y;
            result.M33 = scales.Z;
        }


        public static Fix64Matrix CreateTranslation(FP xPosition, FP yPosition, FP zPosition)
        {
            Fix64Matrix returnMatrix = Identity;

            returnMatrix.M41 = xPosition;
            returnMatrix.M42 = yPosition;
            returnMatrix.M43 = zPosition;

            return returnMatrix;
        }


        public static void CreateTranslation(FP xPosition, FP yPosition, FP zPosition, out Fix64Matrix result)
        {
            result = Identity;

            result.M41 = xPosition;
            result.M42 = yPosition;
            result.M43 = zPosition;
        }


        public static Fix64Matrix CreateTranslation(Fix64Vector3 position)
        {
            Fix64Matrix returnMatrix = Identity;

            returnMatrix.M41 = position.X;
            returnMatrix.M42 = position.Y;
            returnMatrix.M43 = position.Z;

            return returnMatrix;
        }


        public static void CreateTranslation(ref Fix64Vector3 position, out Fix64Matrix result)
        {
            result = Identity;

            result.M41 = position.X;
            result.M42 = position.Y;
            result.M43 = position.Z;
        }

        public static Fix64Matrix Divide(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            Fix64Matrix ret;
            Divide(ref matrix1, ref matrix2, out ret);
            return ret;
        }


        public static void Divide(ref Fix64Matrix matrix1, ref Fix64Matrix matrix2, out Fix64Matrix result)
        {
            Fix64Matrix inverse = Invert(matrix2);
            Multiply(ref matrix1, ref inverse, out result);
        }


        public static Fix64Matrix Divide(Fix64Matrix matrix1, FP divider)
        {
            Fix64Matrix ret;
            Divide(ref matrix1, divider, out ret);
            return ret;
        }


        public static void Divide(ref Fix64Matrix matrix1, FP divider, out Fix64Matrix result)
        {
            FP inverseDivider = 1f / divider;
            Multiply(ref matrix1, inverseDivider, out result);
        }

        public static Fix64Matrix Invert(Fix64Matrix matrix)
        {
            Invert(ref matrix, out matrix);
            return matrix;
        }


        public static void Invert(ref Fix64Matrix matrix, out Fix64Matrix result)
        {
            //
            // Use Laplace expansion theorem to calculate the inverse of a 4x4 matrix
            // 
            // 1. Calculate the 2x2 determinants needed and the 4x4 determinant based on the 2x2 determinants 
            // 2. Create the adjugate matrix, which satisfies: A * adj(A) = det(A) * I
            // 3. Divide adjugate matrix with the determinant to find the inverse

            FP det1 = matrix.M11 * matrix.M22 - matrix.M12 * matrix.M21;
            FP det2 = matrix.M11 * matrix.M23 - matrix.M13 * matrix.M21;
            FP det3 = matrix.M11 * matrix.M24 - matrix.M14 * matrix.M21;
            FP det4 = matrix.M12 * matrix.M23 - matrix.M13 * matrix.M22;
            FP det5 = matrix.M12 * matrix.M24 - matrix.M14 * matrix.M22;
            FP det6 = matrix.M13 * matrix.M24 - matrix.M14 * matrix.M23;
            FP det7 = matrix.M31 * matrix.M42 - matrix.M32 * matrix.M41;
            FP det8 = matrix.M31 * matrix.M43 - matrix.M33 * matrix.M41;
            FP det9 = matrix.M31 * matrix.M44 - matrix.M34 * matrix.M41;
            FP det10 = matrix.M32 * matrix.M43 - matrix.M33 * matrix.M42;
            FP det11 = matrix.M32 * matrix.M44 - matrix.M34 * matrix.M42;
            FP det12 = matrix.M33 * matrix.M44 - matrix.M34 * matrix.M43;

            FP detMatrix = (FP)(det1 * det12 - det2 * det11 + det3 * det10 + det4 * det9 - det5 * det8 + det6 * det7);

            FP invDetMatrix = 1f / detMatrix;

            Fix64Matrix ret; // Allow for matrix and result to point to the same structure

            ret.M11 = (matrix.M22 * det12 - matrix.M23 * det11 + matrix.M24 * det10) * invDetMatrix;
            ret.M12 = (-matrix.M12 * det12 + matrix.M13 * det11 - matrix.M14 * det10) * invDetMatrix;
            ret.M13 = (matrix.M42 * det6 - matrix.M43 * det5 + matrix.M44 * det4) * invDetMatrix;
            ret.M14 = (-matrix.M32 * det6 + matrix.M33 * det5 - matrix.M34 * det4) * invDetMatrix;
            ret.M21 = (-matrix.M21 * det12 + matrix.M23 * det9 - matrix.M24 * det8) * invDetMatrix;
            ret.M22 = (matrix.M11 * det12 - matrix.M13 * det9 + matrix.M14 * det8) * invDetMatrix;
            ret.M23 = (-matrix.M41 * det6 + matrix.M43 * det3 - matrix.M44 * det2) * invDetMatrix;
            ret.M24 = (matrix.M31 * det6 - matrix.M33 * det3 + matrix.M34 * det2) * invDetMatrix;
            ret.M31 = (matrix.M21 * det11 - matrix.M22 * det9 + matrix.M24 * det7) * invDetMatrix;
            ret.M32 = (-matrix.M11 * det11 + matrix.M12 * det9 - matrix.M14 * det7) * invDetMatrix;
            ret.M33 = (matrix.M41 * det5 - matrix.M42 * det3 + matrix.M44 * det1) * invDetMatrix;
            ret.M34 = (-matrix.M31 * det5 + matrix.M32 * det3 - matrix.M34 * det1) * invDetMatrix;
            ret.M41 = (-matrix.M21 * det10 + matrix.M22 * det8 - matrix.M23 * det7) * invDetMatrix;
            ret.M42 = (matrix.M11 * det10 - matrix.M12 * det8 + matrix.M13 * det7) * invDetMatrix;
            ret.M43 = (-matrix.M41 * det4 + matrix.M42 * det2 - matrix.M43 * det1) * invDetMatrix;
            ret.M44 = (matrix.M31 * det4 - matrix.M32 * det2 + matrix.M33 * det1) * invDetMatrix;

            result = ret;
        }


        public static Fix64Matrix Lerp(Fix64Matrix matrix1, Fix64Matrix matrix2, FP amount)
        {
            throw new NotImplementedException();
        }


        public static void Lerp(ref Fix64Matrix matrix1, ref Fix64Matrix matrix2, FP amount, out Fix64Matrix result)
        {
            throw new NotImplementedException();
        }

        public static Fix64Matrix Multiply(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            Fix64Matrix ret;
            Multiply(ref matrix1, ref matrix2, out ret);
            return ret;
        }


        public static void Multiply(ref Fix64Matrix matrix1, ref Fix64Matrix matrix2, out Fix64Matrix result)
        {
            result.M11 = matrix1.M11 * matrix2.M11 + matrix1.M12 * matrix2.M21 + matrix1.M13 * matrix2.M31 +
                            matrix1.M14 * matrix2.M41;
            result.M12 = matrix1.M11 * matrix2.M12 + matrix1.M12 * matrix2.M22 + matrix1.M13 * matrix2.M32 +
                            matrix1.M14 * matrix2.M42;
            result.M13 = matrix1.M11 * matrix2.M13 + matrix1.M12 * matrix2.M23 + matrix1.M13 * matrix2.M33 +
                            matrix1.M14 * matrix2.M43;
            result.M14 = matrix1.M11 * matrix2.M14 + matrix1.M12 * matrix2.M24 + matrix1.M13 * matrix2.M34 +
                            matrix1.M14 * matrix2.M44;

            result.M21 = matrix1.M21 * matrix2.M11 + matrix1.M22 * matrix2.M21 + matrix1.M23 * matrix2.M31 +
                            matrix1.M24 * matrix2.M41;
            result.M22 = matrix1.M21 * matrix2.M12 + matrix1.M22 * matrix2.M22 + matrix1.M23 * matrix2.M32 +
                            matrix1.M24 * matrix2.M42;
            result.M23 = matrix1.M21 * matrix2.M13 + matrix1.M22 * matrix2.M23 + matrix1.M23 * matrix2.M33 +
                            matrix1.M24 * matrix2.M43;
            result.M24 = matrix1.M21 * matrix2.M14 + matrix1.M22 * matrix2.M24 + matrix1.M23 * matrix2.M34 +
                            matrix1.M24 * matrix2.M44;

            result.M31 = matrix1.M31 * matrix2.M11 + matrix1.M32 * matrix2.M21 + matrix1.M33 * matrix2.M31 +
                            matrix1.M34 * matrix2.M41;
            result.M32 = matrix1.M31 * matrix2.M12 + matrix1.M32 * matrix2.M22 + matrix1.M33 * matrix2.M32 +
                            matrix1.M34 * matrix2.M42;
            result.M33 = matrix1.M31 * matrix2.M13 + matrix1.M32 * matrix2.M23 + matrix1.M33 * matrix2.M33 +
                            matrix1.M34 * matrix2.M43;
            result.M34 = matrix1.M31 * matrix2.M14 + matrix1.M32 * matrix2.M24 + matrix1.M33 * matrix2.M34 +
                            matrix1.M34 * matrix2.M44;

            result.M41 = matrix1.M41 * matrix2.M11 + matrix1.M42 * matrix2.M21 + matrix1.M43 * matrix2.M31 +
                            matrix1.M44 * matrix2.M41;
            result.M42 = matrix1.M41 * matrix2.M12 + matrix1.M42 * matrix2.M22 + matrix1.M43 * matrix2.M32 +
                            matrix1.M44 * matrix2.M42;
            result.M43 = matrix1.M41 * matrix2.M13 + matrix1.M42 * matrix2.M23 + matrix1.M43 * matrix2.M33 +
                            matrix1.M44 * matrix2.M43;
            result.M44 = matrix1.M41 * matrix2.M14 + matrix1.M42 * matrix2.M24 + matrix1.M43 * matrix2.M34 +
                            matrix1.M44 * matrix2.M44;
        }


        public static Fix64Matrix Multiply(Fix64Matrix matrix1, FP factor)
        {
            matrix1.M11 *= factor;
            matrix1.M12 *= factor;
            matrix1.M13 *= factor;
            matrix1.M14 *= factor;
            matrix1.M21 *= factor;
            matrix1.M22 *= factor;
            matrix1.M23 *= factor;
            matrix1.M24 *= factor;
            matrix1.M31 *= factor;
            matrix1.M32 *= factor;
            matrix1.M33 *= factor;
            matrix1.M34 *= factor;
            matrix1.M41 *= factor;
            matrix1.M42 *= factor;
            matrix1.M43 *= factor;
            matrix1.M44 *= factor;
            return matrix1;
        }


        public static void Multiply(ref Fix64Matrix matrix1, FP factor, out Fix64Matrix result)
        {
            result.M11 = matrix1.M11 * factor;
            result.M12 = matrix1.M12 * factor;
            result.M13 = matrix1.M13 * factor;
            result.M14 = matrix1.M14 * factor;
            result.M21 = matrix1.M21 * factor;
            result.M22 = matrix1.M22 * factor;
            result.M23 = matrix1.M23 * factor;
            result.M24 = matrix1.M24 * factor;
            result.M31 = matrix1.M31 * factor;
            result.M32 = matrix1.M32 * factor;
            result.M33 = matrix1.M33 * factor;
            result.M34 = matrix1.M34 * factor;
            result.M41 = matrix1.M41 * factor;
            result.M42 = matrix1.M42 * factor;
            result.M43 = matrix1.M43 * factor;
            result.M44 = matrix1.M44 * factor;
        }


        public static Fix64Matrix Negate(Fix64Matrix matrix)
        {
            Multiply(ref matrix, -1.0f, out matrix);
            return matrix;
        }


        public static void Negate(ref Fix64Matrix matrix, out Fix64Matrix result)
        {
            Multiply(ref matrix, -1.0f, out result);
        }

        public static Fix64Matrix Subtract(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            matrix1.M11 -= matrix2.M11;
            matrix1.M12 -= matrix2.M12;
            matrix1.M13 -= matrix2.M13;
            matrix1.M14 -= matrix2.M14;
            matrix1.M21 -= matrix2.M21;
            matrix1.M22 -= matrix2.M22;
            matrix1.M23 -= matrix2.M23;
            matrix1.M24 -= matrix2.M24;
            matrix1.M31 -= matrix2.M31;
            matrix1.M32 -= matrix2.M32;
            matrix1.M33 -= matrix2.M33;
            matrix1.M34 -= matrix2.M34;
            matrix1.M41 -= matrix2.M41;
            matrix1.M42 -= matrix2.M42;
            matrix1.M43 -= matrix2.M43;
            matrix1.M44 -= matrix2.M44;
            return matrix1;
        }

        public static void Subtract(ref Fix64Matrix matrix1, ref Fix64Matrix matrix2, out Fix64Matrix result)
        {
            result.M11 = matrix1.M11 - matrix2.M11;
            result.M12 = matrix1.M12 - matrix2.M12;
            result.M13 = matrix1.M13 - matrix2.M13;
            result.M14 = matrix1.M14 - matrix2.M14;
            result.M21 = matrix1.M21 - matrix2.M21;
            result.M22 = matrix1.M22 - matrix2.M22;
            result.M23 = matrix1.M23 - matrix2.M23;
            result.M24 = matrix1.M24 - matrix2.M24;
            result.M31 = matrix1.M31 - matrix2.M31;
            result.M32 = matrix1.M32 - matrix2.M32;
            result.M33 = matrix1.M33 - matrix2.M33;
            result.M34 = matrix1.M34 - matrix2.M34;
            result.M41 = matrix1.M41 - matrix2.M41;
            result.M42 = matrix1.M42 - matrix2.M42;
            result.M43 = matrix1.M43 - matrix2.M43;
            result.M44 = matrix1.M44 - matrix2.M44;
        }

        public static Fix64Matrix Transpose(Fix64Matrix matrix)
        {
            Fix64Matrix ret;
            Transpose(ref matrix, out ret);
            return ret;
        }


        public static void Transpose(ref Fix64Matrix matrix, out Fix64Matrix result)
        {
            result.M11 = matrix.M11;
            result.M12 = matrix.M21;
            result.M13 = matrix.M31;
            result.M14 = matrix.M41;

            result.M21 = matrix.M12;
            result.M22 = matrix.M22;
            result.M23 = matrix.M32;
            result.M24 = matrix.M42;

            result.M31 = matrix.M13;
            result.M32 = matrix.M23;
            result.M33 = matrix.M33;
            result.M34 = matrix.M43;

            result.M41 = matrix.M14;
            result.M42 = matrix.M24;
            result.M43 = matrix.M34;
            result.M44 = matrix.M44;
        }

        #endregion Public Static Methods

        #region Public Methods

        public FP Determinant()
        {
            FP minor1, minor2, minor3, minor4, minor5, minor6;

            minor1 = M31 * M42 - M32 * M41;
            minor2 = M31 * M43 - M33 * M41;
            minor3 = M31 * M44 - M34 * M41;
            minor4 = M32 * M43 - M33 * M42;
            minor5 = M32 * M44 - M34 * M42;
            minor6 = M33 * M44 - M34 * M43;

            return M11 * (M22 * minor6 - M23 * minor5 + M24 * minor4) -
                    M12 * (M21 * minor6 - M23 * minor3 + M24 * minor2) +
                    M13 * (M21 * minor5 - M22 * minor3 + M24 * minor1) -
                    M14 * (M21 * minor4 - M22 * minor2 + M23 * minor1);
        }

        public bool Equals(Fix64Matrix other)
        {
            return this == other;
        }

        #endregion Public Methods

        #region Operators

        public static Fix64Matrix operator +(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            Add(ref matrix1, ref matrix2, out matrix1);
            return matrix1;
        }

        public static Fix64Matrix operator /(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            Fix64Matrix ret;
            Divide(ref matrix1, ref matrix2, out ret);
            return ret;
        }

        public static Fix64Matrix operator /(Fix64Matrix matrix1, FP divider)
        {
            Fix64Matrix ret;
            Divide(ref matrix1, divider, out ret);
            return ret;
        }

        public static bool operator ==(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            return (matrix1.M11 == matrix2.M11) && (matrix1.M12 == matrix2.M12) &&
                    (matrix1.M13 == matrix2.M13) && (matrix1.M14 == matrix2.M14) &&
                    (matrix1.M21 == matrix2.M21) && (matrix1.M22 == matrix2.M22) &&
                    (matrix1.M23 == matrix2.M23) && (matrix1.M24 == matrix2.M24) &&
                    (matrix1.M31 == matrix2.M31) && (matrix1.M32 == matrix2.M32) &&
                    (matrix1.M33 == matrix2.M33) && (matrix1.M34 == matrix2.M34) &&
                    (matrix1.M41 == matrix2.M41) && (matrix1.M42 == matrix2.M42) &&
                    (matrix1.M43 == matrix2.M43) && (matrix1.M44 == matrix2.M44);
        }

        public static bool operator !=(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            return !(matrix1 == matrix2);
        }

        public static Fix64Matrix operator *(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            Fix64Matrix returnMatrix = new Fix64Matrix();
            Multiply(ref matrix1, ref matrix2, out returnMatrix);
            return returnMatrix;
        }

        public static Fix64Matrix operator *(Fix64Matrix matrix, FP scaleFactor)
        {
            Multiply(ref matrix, scaleFactor, out matrix);
            return matrix;
        }

        public static Fix64Matrix operator *(FP scaleFactor, Fix64Matrix matrix)
        {
            Fix64Matrix target;
            target.M11 = matrix.M11 * scaleFactor;
            target.M12 = matrix.M12 * scaleFactor;
            target.M13 = matrix.M13 * scaleFactor;
            target.M14 = matrix.M14 * scaleFactor;
            target.M21 = matrix.M21 * scaleFactor;
            target.M22 = matrix.M22 * scaleFactor;
            target.M23 = matrix.M23 * scaleFactor;
            target.M24 = matrix.M24 * scaleFactor;
            target.M31 = matrix.M31 * scaleFactor;
            target.M32 = matrix.M32 * scaleFactor;
            target.M33 = matrix.M33 * scaleFactor;
            target.M34 = matrix.M34 * scaleFactor;
            target.M41 = matrix.M41 * scaleFactor;
            target.M42 = matrix.M42 * scaleFactor;
            target.M43 = matrix.M43 * scaleFactor;
            target.M44 = matrix.M44 * scaleFactor;
            return target;
        }

        public static Fix64Matrix operator -(Fix64Matrix matrix1, Fix64Matrix matrix2)
        {
            Fix64Matrix returnMatrix = new Fix64Matrix();
            Subtract(ref matrix1, ref matrix2, out returnMatrix);
            return returnMatrix;
        }


        public static Fix64Matrix operator -(Fix64Matrix matrix1)
        {
            Negate(ref matrix1, out matrix1);
            return matrix1;
        }

        #endregion

        #region Object Overrides

        public override bool Equals(object obj)
        {
            return this == (Fix64Matrix)obj;
        }

        public override int GetHashCode()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return "{ {M11:" + M11 + " M12:" + M12 + " M13:" + M13 + " M14:" + M14 + "}" +
                    " {M21:" + M21 + " M22:" + M22 + " M23:" + M23 + " M24:" + M24 + "}" +
                    " {M31:" + M31 + " M32:" + M32 + " M33:" + M33 + " M34:" + M34 + "}" +
                    " {M41:" + M41 + " M42:" + M42 + " M43:" + M43 + " M44:" + M44 + "} }";
        }

        #endregion
    }
}