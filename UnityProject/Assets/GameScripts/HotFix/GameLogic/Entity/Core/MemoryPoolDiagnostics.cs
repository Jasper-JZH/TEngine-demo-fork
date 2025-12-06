using System;
using System.Collections.Generic;
using System.Diagnostics;
using TEngine;

namespace GameLogic.Entity.Core
{
    /// <summary>
    /// 内存池诊断工具。
    /// 用于监控MemoryPool的使用情况和检测潜在的内存泄漏。
    /// </summary>
    public static class MemoryPoolDiagnostics
    {
        /// <summary>
        /// 内存池统计信息。
        /// </summary>
        public class PoolStatistics
        {
            public string TypeName { get; set; }
            public int TotalAcquired { get; set; }
            public int TotalReleased { get; set; }
            public int CurrentActive { get; set; }
            public int PeakActive { get; set; }
            public int LeakCount { get; set; }
            public float AverageLifetime { get; set; }
            public float TotalAcquisitionTime { get; set; }
            public float TotalReleaseTime { get; set; }
        }

        private static readonly Dictionary<Type, PoolStatistics> _statistics = new Dictionary<Type, PoolStatistics>();
        private static readonly Dictionary<Type, List<long>> _activeObjects = new Dictionary<Type, List<long>>();
        private static readonly object _lockObject = new object();
        private static bool _isInitialized = false;
        private static bool _enableDetailedTracking = false;

        /// <summary>
        /// 是否启用详细跟踪（会影响性能，仅在调试时启用）。
        /// </summary>
        public static bool EnableDetailedTracking
        {
            get => _enableDetailedTracking;
            set => _enableDetailedTracking = value;
        }

        /// <summary>
        /// 初始化内存池诊断。
        /// </summary>
        public static void Initialize()
        {
            if (_isInitialized) return;

            lock (_lockObject)
            {
                _statistics.Clear();
                _activeObjects.Clear();
                _isInitialized = true;

                Log.Info("[MemoryPoolDiagnostics] 内存池诊断已初始化");
            }
        }

        /// <summary>
        /// 记录对象获取。
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="obj">获取的对象</param>
        public static void RecordAcquire<T>(T obj) where T : class, IMemory
        {
            if (!_isInitialized) return;

            var type = typeof(T);
            var objectId = GetObjectId(obj);

            lock (_lockObject)
            {
                if (!_statistics.ContainsKey(type))
                {
                    _statistics[type] = new PoolStatistics
                    {
                        TypeName = type.Name
                    };
                }

                if (!_activeObjects.ContainsKey(type))
                {
                    _activeObjects[type] = new List<long>();
                }

                var stats = _statistics[type];
                var activeList = _activeObjects[type];

                stats.TotalAcquired++;
                activeList.Add(objectId);

                // 更新当前活跃数量和峰值
                stats.CurrentActive = activeList.Count;
                if (activeList.Count > stats.PeakActive)
                {
                    stats.PeakActive = activeList.Count;
                }

                // 记录获取时间
                if (_enableDetailedTracking)
                {
                    stats.TotalAcquisitionTime += Time.deltaTime;
                }
            }
        }

        /// <summary>
        /// 记录对象释放。
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="obj">释放的对象</param>
        public static void RecordRelease<T>(T obj) where T : class, IMemory
        {
            if (!_isInitialized) return;

            var type = typeof(T);
            var objectId = GetObjectId(obj);

            lock (_lockObject)
            {
                if (!_statistics.ContainsKey(type))
                {
                    Log.Warning($"[MemoryPoolDiagnostics] 释放未记录的对象类型: {type.Name}");
                    return;
                }

                var stats = _statistics[type];
                var activeList = _activeObjects[type];

                stats.TotalReleased++;

                if (activeList.Contains(objectId))
                {
                    activeList.Remove(objectId);
                    stats.CurrentActive = activeList.Count;

                    // 记录释放时间
                    if (_enableDetailedTracking)
                    {
                        stats.TotalReleaseTime += Time.deltaTime;
                    }
                }
                else
                {
                    Log.Warning($"[MemoryPoolDiagnostics] 尝试释放未激活的对象: {type.Name}, ID: {objectId}");
                }
            }
        }

        /// <summary>
        /// 获取所有统计信息。
        /// </summary>
        /// <returns>统计信息字典</returns>
        public static Dictionary<Type, PoolStatistics> GetAllStatistics()
        {
            lock (_lockObject)
            {
                return new Dictionary<Type, PoolStatistics>(_statistics);
            }
        }

        /// <summary>
        /// 获取指定类型的统计信息。
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <returns>统计信息</returns>
        public static PoolStatistics GetStatistics<T>() where T : class, IMemory
        {
            var type = typeof(T);
            lock (_lockObject)
            {
                return _statistics.TryGetValue(type, out var stats) ? stats : null;
            }
        }

        /// <summary>
        /// 检测内存泄漏。
        /// </summary>
        /// <returns>泄漏报告</returns>
        public static string DetectLeaks()
        {
            lock (_lockObject)
            {
                var report = "=== 内存泄漏检测报告 ===\n";
                var hasLeaks = false;

                foreach (var kvp in _statistics)
                {
                    var type = kvp.Key;
                    var stats = kvp.Value;
                    var activeList = _activeObjects.ContainsKey(type) ? _activeObjects[type] : new List<long>();

                    // 计算泄漏数量
                    int leakCount = stats.TotalAcquired - stats.TotalReleased;
                    stats.LeakCount = leakCount;

                    if (leakCount > 0)
                    {
                        hasLeaks = true;
                        report += $"⚠️ 类型: {type.Name}\n";
                        report += $"   获取总数: {stats.TotalAcquired}\n";
                        report += $"   释放总数: {stats.TotalReleased}\n";
                        report += $"   泄漏数量: {leakCount}\n";
                        report += $"   当前活跃: {stats.CurrentActive}\n";
                        report += $"   峰值活跃: {stats.PeakActive}\n";

                        if (_enableDetailedTracking && stats.TotalAcquired > 0)
                        {
                            float avgAcquireTime = stats.TotalAcquisitionTime / stats.TotalAcquired;
                            float avgReleaseTime = stats.TotalReleaseTime / stats.TotalReleased;
                            report += $"   平均获取时间: {avgAcquireTime:F4}ms\n";
                            report += $"   平均释放时间: {avgReleaseTime:F4}ms\n";
                        }
                    }
                }

                if (!hasLeaks)
                {
                    report += "✅ 未检测到内存泄漏\n";
                }

                report += "=== 报告结束 ===";

                Log.Info("[MemoryPoolDiagnostics] 内存泄漏检测完成");
                return report;
            }
        }

        /// <summary>
        /// 重置所有统计信息。
        /// </summary>
        public static void ResetStatistics()
        {
            lock (_lockObject)
            {
                foreach (var stats in _statistics.Values)
                {
                    stats.TotalAcquired = 0;
                    stats.TotalReleased = 0;
                    stats.CurrentActive = 0;
                    stats.PeakActive = 0;
                    stats.LeakCount = 0;
                    stats.AverageLifetime = 0f;
                    stats.TotalAcquisitionTime = 0f;
                    stats.TotalReleaseTime = 0f;
                }

                foreach (var list in _activeObjects.Values)
                {
                    list.Clear();
                }

                Log.Info("[MemoryPoolDiagnostics] 统计信息已重置");
            }
        }

        /// <summary>
        /// 打印统计报告到日志。
        /// </summary>
        public static void PrintStatisticsReport()
        {
            var report = GenerateStatisticsReport();
            Log.Info($"[MemoryPoolDiagnostics]\n{report}");
        }

        /// <summary>
        /// 生成统计报告。
        /// </summary>
        /// <returns>统计报告字符串</returns>
        private static string GenerateStatisticsReport()
        {
            lock (_lockObject)
            {
                var report = "=== 内存池统计报告 ===\n";

                foreach (var kvp in _statistics)
                {
                    var type = kvp.Key;
                    var stats = kvp.Value;

                    report += $"类型: {type.Name}\n";
                    report += $"  获取总数: {stats.TotalAcquired}\n";
                    report += $"  释放总数: {stats.TotalReleased}\n";
                    report += $"  当前活跃: {stats.CurrentActive}\n";
                    report += $"  峰值活跃: {stats.PeakActive}\n";
                    report += $"  泄漏数量: {stats.LeakCount}\n";

                    if (stats.LeakCount > 0)
                    {
                        report += $"  ⚠️ 检测到泄漏！\n";
                    }

                    if (_enableDetailedTracking && stats.TotalAcquired > 0)
                    {
                        float avgAcquireTime = stats.TotalAcquisitionTime / stats.TotalAcquired;
                        float avgReleaseTime = stats.TotalReleaseTime / stats.TotalReleased;
                        report += $"  平均获取时间: {avgAcquireTime:F4}ms\n";
                        report += $"  平均释放时间: {avgReleaseTime:F4}ms\n";
                    }

                    report += "\n";
                }

                report += "=== 报告结束 ===";
                return report;
            }
        }

        /// <summary>
        /// 获取对象的唯一ID（用于跟踪）。
        /// </summary>
        /// <param name="obj">对象</param>
        /// <returns>对象ID</returns>
        private static long GetObjectId(IMemory obj)
        {
            // 使用对象的哈希码作为ID
            return obj.GetHashCode();
        }

        /// <summary>
        /// 清理诊断资源。
        /// </summary>
        public static void Cleanup()
        {
            lock (_lockObject)
            {
                _statistics.Clear();
                _activeObjects.Clear();
                _isInitialized = false;

                Log.Info("[MemoryPoolDiagnostics] 诊断工具已清理");
            }
        }
    }
}