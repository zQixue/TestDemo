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
/// <summary>
/// Contains common math operations.
/// </summary>

namespace Microsoft.MathLibs.Math
{
    public sealed class Fix64Math
    {
        /// <summary>
        /// PI constant.
        /// </summary>
        public static FP Pi = FP.Pi;

        /**
        *  @brief PI over 2 constant.
        **/
        public static FP PiOver2 = FP.PiOver2;

        /// <summary>
        /// A small value often used to decide if numeric 
        /// results are zero.
        /// </summary>
        public static FP Epsilon = FP.Epsilon;

        /**
        *  @brief Degree to radians constant.
        **/
        public static FP Deg2Rad = FP.Deg2Rad;

        /**
        *  @brief Radians to degree constant.
        **/
        public static FP Rad2Deg = FP.Rad2Deg;

        /// <summary>
        /// Gets the square root.
        /// </summary>
        /// <param name="number">The number to get the square root from.</param>
        /// <returns></returns>
        #region public static FP Sqrt(FP number)
        public static FP Sqrt(FP number)
        {
            return FP.Sqrt(number);
        }
        #endregion

        /// <summary>
        /// Gets the maximum number of two values.
        /// </summary>
        /// <param name="val1">The first value.</param>
        /// <param name="val2">The second value.</param>
        /// <returns>Returns the largest value.</returns>
        #region public static FP Max(FP val1, FP val2)
        public static FP Max(FP val1, FP val2)
        {
            return (val1 > val2) ? val1 : val2;
        }
        #endregion

        /// <summary>
        /// Gets the minimum number of two values.
        /// </summary>
        /// <param name="val1">The first value.</param>
        /// <param name="val2">The second value.</param>
        /// <returns>Returns the smallest value.</returns>
        #region public static FP Min(FP val1, FP val2)
        public static FP Min(FP val1, FP val2)
        {
            return (val1 < val2) ? val1 : val2;
        }

        public static void Min(ref FP val1, ref FP val2, out FP result)
        {
            result = (val1 < val2) ? val1 : val2;
        }
        #endregion

        /// <summary>
        /// Gets the maximum number of three values.
        /// </summary>
        /// <param name="val1">The first value.</param>
        /// <param name="val2">The second value.</param>
        /// <param name="val3">The third value.</param>
        /// <returns>Returns the largest value.</returns>
        #region public static FP Max(FP val1, FP val2,FP val3)
        public static FP Max(FP val1, FP val2, FP val3)
        {
            FP max12 = (val1 > val2) ? val1 : val2;
            return (max12 > val3) ? max12 : val3;
        }
        #endregion

        /// <summary>
        /// Returns a number which is within [min,max]
        /// </summary>
        /// <param name="value">The value to clamp.</param>
        /// <param name="min">The minimum value.</param>
        /// <param name="max">The maximum value.</param>
        /// <returns>The clamped value.</returns>
        #region public static FP Clamp(FP value, FP min, FP max)
        public static FP Clamp(FP value, FP min, FP max)
        {
            value = (value > max) ? max : value;
            value = (value < min) ? min : value;
            return value;
        }
        #endregion

        /// <summary>
        /// Changes every sign of the matrix entry to '+'
        /// </summary>
        /// <param name="matrix">The matrix.</param>
        /// <param name="result">The absolute matrix.</param>
        #region public static void Absolute(ref JMatrix matrix,out JMatrix result)
        public static void Absolute(ref Fix64Matrix matrix, out Fix64Matrix result)
        {
            result.M11 = FP.Abs(matrix.M11);
            result.M12 = FP.Abs(matrix.M12);
            result.M13 = FP.Abs(matrix.M13);
            result.M14 = FP.Abs(matrix.M14);
            result.M21 = FP.Abs(matrix.M21);
            result.M22 = FP.Abs(matrix.M22);
            result.M23 = FP.Abs(matrix.M23);
            result.M24 = FP.Abs(matrix.M24);
            result.M31 = FP.Abs(matrix.M31);
            result.M32 = FP.Abs(matrix.M32);
            result.M33 = FP.Abs(matrix.M33);
            result.M34 = FP.Abs(matrix.M34);
            result.M41 = FP.Abs(matrix.M41);
            result.M42 = FP.Abs(matrix.M42);
            result.M43 = FP.Abs(matrix.M43);
            result.M44 = FP.Abs(matrix.M44);
        }
        #endregion

        /// <summary>
        /// Returns the sine of value.
        /// </summary>
        public static FP Sin(FP value)
        {
            return FP.FastSin(value);
        }

        /// <summary>
        /// Returns the cosine of value.
        /// </summary>
        public static FP Cos(FP value)
        {
            return FP.FastCos(value);
        }

        /// <summary>
        /// Returns the tan of value.
        /// </summary>
        public static FP Tan(FP value)
        {
            return FP.Tan(value);
        }

        /// <summary>
        /// Returns the arc sine of value.
        /// </summary>
        public static FP Asin(FP value)
        {
            return FP.Asin(value);
        }

        /// <summary>
        /// Returns the arc cosine of value.
        /// </summary>
        public static FP Acos(FP value)
        {
            return FP.Acos(value);
        }

        /// <summary>
        /// Returns the arc tan of value.
        /// </summary>
        public static FP Atan(FP value)
        {
            return FP.Atan(value);
        }

        /// <summary>
        /// Returns the arc tan of coordinates x-y.
        /// </summary>
        public static FP Atan2(FP y, FP x)
        {
            return FP.Atan2(y, x);
        }

        /// <summary>
        /// Returns the largest integer less than or equal to the specified number.
        /// </summary>
        public static FP Floor(FP value)
        {
            return FP.Floor(value);
        }

        /// <summary>
        /// Returns the smallest integral value that is greater than or equal to the specified number.
        /// </summary>
        public static FP Ceiling(FP value)
        {
            return FP.Ceiling(value);
        }

        /// <summary>
        /// Rounds a value to the nearest integral value.
        /// If the value is halfway between an even and an uneven value, returns the even value.
        /// </summary>
        public static FP Round(FP value)
        {
            return FP.Round(value);
        }

        /// <summary>
        /// Returns a number indicating the sign of a Fix64 number.
        /// Returns 1 if the value is positive, 0 if is 0, and -1 if it is negative.
        /// </summary>
        public static int Sign(FP value)
        {
            return FP.Sign(value);
        }

        /// <summary>
        /// Returns the absolute value of a Fix64 number.
        /// Note: Abs(Fix64.MinValue) == Fix64.MaxValue.
        /// </summary>
        public static FP Abs(FP value)
        {
            return FP.Abs(value);
        }

        public static FP Barycentric(FP value1, FP value2, FP value3, FP amount1, FP amount2)
        {
            return value1 + (value2 - value1) * amount1 + (value3 - value1) * amount2;
        }

        public static FP CatmullRom(FP value1, FP value2, FP value3, FP value4, FP amount)
        {
            // Using formula from http://www.mvps.org/directx/articles/catmull/
            // Internally using FPs not to lose precission
            FP amountSquared = amount * amount;
            FP amountCubed = amountSquared * amount;
            return (FP)(0.5 * (2.0 * value2 +
                                    (value3 - value1) * amount +
                                    (2.0 * value1 - 5.0 * value2 + 4.0 * value3 - value4) * amountSquared +
                                    (3.0 * value2 - value1 - 3.0 * value3 + value4) * amountCubed));
        }

        public static FP Distance(FP value1, FP value2)
        {
            return FP.Abs(value1 - value2);
        }

        public static FP Hermite(FP value1, FP tangent1, FP value2, FP tangent2, FP amount)
        {
            // All transformed to FP not to lose precission
            // Otherwise, for high numbers of param:amount the result is NaN instead of Infinity
            FP v1 = value1, v2 = value2, t1 = tangent1, t2 = tangent2, s = amount, result;
            FP sCubed = s * s * s;
            FP sSquared = s * s;

            if (amount == 0f)
                result = value1;
            else if (amount == 1f)
                result = value2;
            else
                result = (2 * v1 - 2 * v2 + t2 + t1) * sCubed +
                            (3 * v2 - 3 * v1 - 2 * t1 - t2) * sSquared +
                            t1 * s +
                            v1;
            return (FP)result;
        }

        public static FP Lerp(FP value1, FP value2, FP amount)
        {
            return value1 + (value2 - value1) * amount;
        }

        public static FP SmoothStep(FP value1, FP value2, FP amount)
        {
            // It is expected that 0 < amount < 1
            // If amount < 0, return value1
            // If amount > 1, return value2
            FP result = Clamp(amount, 0f, 1f);
            result = Hermite(value1, 0f, value2, 0f, result);
            return result;
        }

        public static bool Approximately(FP value1, FP value2)
        {
            FP result = Abs(value1 - value2);
            return result < FP.Epsilon;
        }

        /// <summary>
        /// 计算64位定点数的以10为底的对数（使用查表算法）
        /// </summary>
        /// <param name="x">输入值，必须大于0</param>
        /// <returns>log10(x)的结果</returns>
        public static FP Log10(FP x)
        {
            return Log10FastLut(x);
        }



        /// <summary>
        /// 基于查表的快速Log10实现
        /// </summary>
        /// <param name="x">输入值，必须大于0</param>
        /// <returns>log10(x)的结果</returns>
        public static FP Log10FastLut(FP x)
        {
            // 边界条件检查
            if (x._serializedValue <= 0)
            {
                return FP.FromRaw(-2147483648L << 32); // 返回负无穷的近似值
            }
            
            if (x._serializedValue == FP.One._serializedValue)
            {
                return FP.Zero; // log10(1) = 0
            }

            // 使用log10(x) = log10(10^k * m) = k + log10(m)的分解方法
            // 其中k是整数，m在[1,10)范围内
            
            long value = x._serializedValue;
            int scale = 0;
            
            // 预设的常量
            const long ONE_FIXED = 1L << 32;        // 1.0
            const long TEN_FIXED = 10L << 32;       // 10.0
            const long HUNDRED_FIXED = 100L << 32;  // 100.0
            const long THOUSAND_FIXED = 1000L << 32; // 1000.0
            
            // 快速缩放到合理范围
            if (value >= THOUSAND_FIXED)
            {
                while (value >= THOUSAND_FIXED)
                {
                    value /= 1000L;
                    scale += 3;
                }
            }
            else if (value < ONE_FIXED)
            {
                while (value < ONE_FIXED && scale > -100)
                {
                    value *= 1000L;
                    scale -= 3;
                }
            }
            
            // 精确缩放到[1,10)范围
            if (value >= TEN_FIXED)
            {
                if (value >= HUNDRED_FIXED)
                {
                    value /= 100L;
                    scale += 2;
                }
                if (value >= TEN_FIXED)
                {
                    value /= 10L;
                    scale += 1;
                }
            }
            
            // 现在value在[1,10)范围内，使用查表
            FP normalizedValue = FP.FromRaw(value);
            FP mantissaLog = Log10LutLookup(normalizedValue);
            
            // 最终结果：scale + mantissaLog
            return (FP)scale + mantissaLog;
        }

        /// <summary>
        /// 对[1,10)范围内的值进行Log10查表
        /// </summary>
        private static FP Log10LutLookup(FP normalizedValue)
        {
            // 查表范围：[1, 10) -> [0, 1)
            FP adjustedValue = (normalizedValue - FP.One) / ((FP)9); // 映射到[0,1)
            
            // 确保在有效范围内
            if (adjustedValue._serializedValue < 0)
                adjustedValue = FP.Zero;
            if (adjustedValue._serializedValue >= FP.One._serializedValue)
                adjustedValue = FP.One - FP.Epsilon;
            
            // 使用线性插值进行查表
            FP rawIndex = adjustedValue * (FP.Log10Lut.Length - 1);
            int index = (int)FP.Floor(rawIndex);
            FP indexError = rawIndex - (FP)index;
            
            // 边界检查
            if (index >= FP.Log10Lut.Length - 1)
            {
                return FP.FromRaw(FP.Log10Lut[FP.Log10Lut.Length - 1]);
            }
            
            // 线性插值
            FP nearestValue = FP.FromRaw(FP.Log10Lut[index]);
            FP nextValue = FP.FromRaw(FP.Log10Lut[index + 1]);
            
            return nearestValue + indexError * (nextValue - nearestValue);
        }

    }
}

