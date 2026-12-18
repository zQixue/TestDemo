using System;
using System.Runtime.Serialization;

namespace Microsoft.Xna.Framework
{
    /// <summary>
    /// 确定性随机数生成器
    /// 支持状态保存与恢复功能，确保重连后随机数序列的一致性
    /// </summary>
    [Serializable]
    public class SyncRandom
    {
        // 随机数内部状态
        [DataMember]
        private uint _state;

        public delegate void Log(params string[] logs);
        
        private Log _log;

        private int Count;

        public void SetLogFunc(Log log)
        {
            _log = log;
        }
        
        
        /// <summary>
        /// 当前随机数状态，可用于保存和恢复随机数生成器状态
        /// </summary>
        public uint State
        {
            get => _state;
            set
            {
                if (value == 0)
                    throw new ArgumentException("随机数种子不能为0");
                _state = value;
            }
        }

        /// <summary>
        /// 使用指定种子初始化随机数生成器
        /// </summary>
        /// <param name="seed">随机数种子，必须非0</param>
        public SyncRandom(uint seed)
        {
            if (seed == 0)
                throw new ArgumentException("随机数种子不能为0");
            
            _state = seed;
            // 初始化时预热一次状态
            NextState();
        }

        /// <summary>
        /// 创建使用随机种子的随机数生成器
        /// </summary>
        public SyncRandom()
        {
            // 使用当前时间戳作为随机种子
            // DateTime.Now.Ticks返回自0001年1月1日以来的100纳秒时间刻度数
            // 通过位运算和取模确保得到一个非零的uint值
            unchecked
            {
                _state = (uint)((DateTime.Now.Ticks & 0x7FFFFFFF) | 0x00000001);
            }
            
            // 初始化时预热一次状态
            NextState();
        }

        /// <summary>
        /// 从现有的状态创建新的随机数生成器实例
        /// </summary>
        /// <param name="state">随机数状态</param>
        /// <returns>新的随机数生成器实例</returns>
        public static SyncRandom FromState(uint state)
        {
            var syncRandom = new SyncRandom();
            syncRandom._state = state;
            return syncRandom;
        }

        /// <summary>
        /// 生成下一个随机整数 [0, int.MaxValue)
        /// </summary>
        public int Next()
        {
            return (int)(NextState() & 0x7FFFFFFF);
        }

        /// <summary>
        /// 生成指定范围内的随机整数 [0, maxValue)
        /// </summary>
        /// <param name="maxValue">上限（不包含）</param>
        public int Next(int maxValue)
        {
            if (maxValue <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxValue), "maxValue 必须大于0");
            
            return (int)((NextState() & 0x7FFFFFFF) % maxValue);
        }

        /// <summary>
        /// 生成指定范围内的随机整数 [minValue, maxValue)
        /// </summary>
        /// <param name="minValue">下限（包含）</param>
        /// <param name="maxValue">上限（不包含）</param>
        public int Next(int minValue, int maxValue)
        {
            if (minValue > maxValue)
                throw new ArgumentOutOfRangeException(nameof(minValue), "minValue 不能大于 maxValue");
            
            int range = maxValue - minValue;
            if (range <= 0)
                return minValue;
            
            return minValue + Next(range);
        }

        /// <summary>
        /// 根据权重随机选择索引
        /// </summary>
        /// <param name="weights">权重数组</param>
        public int RandomPick(int[] weights)
        {
            if (weights == null || weights.Length == 0)
                throw new ArgumentException("权重数组不能为空");
            
            int totalWeight = 0;
            for (int i = 0; i < weights.Length; i++)
            {
                if (weights[i] < 0)
                    throw new ArgumentException("权重不能为负数");
                
                totalWeight += weights[i];
            }
            
            if (totalWeight <= 0)
                throw new ArgumentException("权重总和必须大于0");
            
            int randomValue = Next(totalWeight);
            int accumulatedWeight = 0;
            
            for (int i = 0; i < weights.Length; i++)
            {
                accumulatedWeight += weights[i];
                if (randomValue < accumulatedWeight)
                    return i;
            }
            
            // 理论上不会到达这里，但为了安全返回最后一个索引
            return weights.Length - 1;
        }

        /// <summary>
        /// 打乱数组元素顺序（Fisher-Yates洗牌算法）
        /// </summary>
        /// <typeparam name="T">数组元素类型</typeparam>
        /// <param name="array">要打乱的数组</param>
        public void Shuffle<T>(T[] array)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));
            
            int n = array.Length;
            for (int i = n - 1; i > 0; i--)
            {
                int j = Next(i + 1);
                T temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }

        /// <summary>
        /// 更新随机数生成器状态并返回上一个状态值
        /// 使用XorShift算法生成伪随机数序列
        /// </summary>
        private uint NextState()
        {
            if (_state == 0)
                throw new InvalidOperationException("随机数状态无效（为0），随机数生成器未正确初始化");
            
            uint t = _state;
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;

            Count++;
            if (Count % 5 == 0)
            {
                _log?.Invoke($"Random count {Count} t {t} ");
            }
            
            return t;
        }
    }
} 