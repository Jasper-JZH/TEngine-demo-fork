using System;
using System.Collections.Generic;
using UnityEngine;
using TEngine;
using GameLogic.Entity;
using GameLogic.Entity.Roguelike.Factory;
using GameLogic.Entity.Roguelike.Integration;
using GameLogic.Entity.Roguelike.Components;

namespace GameLogic.Entity.Roguelike.Integration
{
    /// <summary>
    /// Roguelike实体集成验证器。
    /// 验证所有组件的集成和兼容性。
    /// </summary>
    public static class RoguelikeEntityIntegrationValidator
    {
        /// <summary>
        /// 验证结果。
        /// </summary>
        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string ComponentName { get; set; }
            public string ErrorMessage { get; set; }
            public List<string> Warnings { get; set; } = new List<string>();

            public ValidationResult(string componentName, bool isValid, string errorMessage = null)
            {
                ComponentName = componentName;
                IsValid = isValid;
                ErrorMessage = errorMessage;
            }
        }

        /// <summary>
        /// 验证所有组件的集成和兼容性。
        /// </summary>
        /// <returns>验证结果列表</returns>
        public static List<ValidationResult> ValidateAllComponents()
        {
            var results = new List<ValidationResult>();

            Log.Info("[RoguelikeEntityIntegrationValidator] 开始验证所有组件的集成和兼容性");

            // 验证PickupEntityFactory
            results.Add(ValidatePickupEntityFactory());

            // 验证RoguelikeFactoryManager
            results.Add(ValidateRoguelikeFactoryManager());

            // 验证RoguelikeEntityIntegrationManager
            results.Add(ValidateRoguelikeEntityIntegrationManager());

            // 验证组件兼容性
            results.AddRange(ValidateComponentCompatibility());

            // 验证系统集成
            results.AddRange(ValidateSystemIntegration());

            Log.Info("[RoguelikeEntityIntegrationValidator] 组件验证完成");

            return results;
        }

        /// <summary>
        /// 验证PickupEntityFactory。
        /// </summary>
        /// <returns>验证结果</returns>
        private static ValidationResult ValidatePickupEntityFactory()
        {
            try
            {
                // 测试静态方法是否存在
                var createPickupMethod = typeof(PickupEntityFactory).GetMethod("CreatePickup");
                if (createPickupMethod == null)
                {
                    return new ValidationResult("PickupEntityFactory", false, "CreatePickup方法不存在");
                }

                var createExperiencePickupMethod = typeof(PickupEntityFactory).GetMethod("CreateExperiencePickup");
                if (createExperiencePickupMethod == null)
                {
                    return new ValidationResult("PickupEntityFactory", false, "CreateExperiencePickup方法不存在");
                }

                var createPickupFromEnemyMethod = typeof(PickupEntityFactory).GetMethod("CreatePickupFromEnemy");
                if (createPickupFromEnemyMethod == null)
                {
                    return new ValidationResult("PickupEntityFactory", false, "CreatePickupFromEnemy方法不存在");
                }

                Log.Info("[RoguelikeEntityIntegrationValidator] ✓ PickupEntityFactory 验证通过");
                return new ValidationResult("PickupEntityFactory", true);
            }
            catch (Exception ex)
            {
                return new ValidationResult("PickupEntityFactory", false, $"验证异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 验证RoguelikeFactoryManager。
        /// </summary>
        /// <returns>验证结果</returns>
        private static ValidationResult ValidateRoguelikeFactoryManager()
        {
            try
            {
                // // 检查单例模式
                // if (!RoguelikeFactoryManager.IsValid)
                // {
                //     return new ValidationResult("RoguelikeFactoryManager", false, "单例模式验证失败");
                // }

                // // 检查关键方法
                // var factoryManager = RoguelikeFactoryManager.Instance;
                // if (factoryManager == null)
                // {
                //     return new ValidationResult("RoguelikeFactoryManager", false, "无法获取实例");
                // }

                // 检查工厂方法
                var createPlayerMethod = typeof(RoguelikeFactoryManager).GetMethod("CreatePlayer");
                if (createPlayerMethod == null)
                {
                    return new ValidationResult("RoguelikeFactoryManager", false, "CreatePlayer方法不存在");
                }

                var createEnemyMethod = typeof(RoguelikeFactoryManager).GetMethod("CreateEnemy");
                if (createEnemyMethod == null)
                {
                    return new ValidationResult("RoguelikeFactoryManager", false, "CreateEnemy方法不存在");
                }

                var createProjectileMethod = typeof(RoguelikeFactoryManager).GetMethod("CreateProjectile");
                if (createProjectileMethod == null)
                {
                    return new ValidationResult("RoguelikeFactoryManager", false, "CreateProjectile方法不存在");
                }

                var createPickupMethod = typeof(RoguelikeFactoryManager).GetMethod("CreatePickup");
                if (createPickupMethod == null)
                {
                    return new ValidationResult("RoguelikeFactoryManager", false, "CreatePickup方法不存在");
                }

                Log.Info("[RoguelikeEntityIntegrationValidator] ✓ RoguelikeFactoryManager 验证通过");
                return new ValidationResult("RoguelikeFactoryManager", true);
            }
            catch (Exception ex)
            {
                return new ValidationResult("RoguelikeFactoryManager", false, $"验证异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 验证RoguelikeEntityIntegrationManager。
        /// </summary>
        /// <returns>验证结果</returns>
        private static ValidationResult ValidateRoguelikeEntityIntegrationManager()
        {
            try
            {
                // 检查单例模式
                if (!RoguelikeEntityIntegrationManager.IsValid)
                {
                    return new ValidationResult("RoguelikeEntityIntegrationManager", false, "单例模式验证失败");
                }

                // 检查关键方法
                var integrationManager = RoguelikeEntityIntegrationManager.Instance;
                if (integrationManager == null)
                {
                    return new ValidationResult("RoguelikeEntityIntegrationManager", false, "无法获取实例");
                }

                // 检查集成方法
                var initializeMethod = typeof(RoguelikeEntityIntegrationManager).GetMethod("Initialize");
                if (initializeMethod == null)
                {
                    return new ValidationResult("RoguelikeEntityIntegrationManager", false, "Initialize方法不存在");
                }

                var createPlayerMethod = typeof(RoguelikeEntityIntegrationManager).GetMethod("CreatePlayer");
                if (createPlayerMethod == null)
                {
                    return new ValidationResult("RoguelikeEntityIntegrationManager", false, "CreatePlayer方法不存在");
                }

                var createEnemyMethod = typeof(RoguelikeEntityIntegrationManager).GetMethod("CreateEnemy");
                if (createEnemyMethod == null)
                {
                    return new ValidationResult("RoguelikeEntityIntegrationManager", false, "CreateEnemy方法不存在");
                }

                var createProjectileMethod = typeof(RoguelikeEntityIntegrationManager).GetMethod("CreateProjectile");
                if (createProjectileMethod == null)
                {
                    return new ValidationResult("RoguelikeEntityIntegrationManager", false, "CreateProjectile方法不存在");
                }

                var createPickupMethod = typeof(RoguelikeEntityIntegrationManager).GetMethod("CreatePickup");
                if (createPickupMethod == null)
                {
                    return new ValidationResult("RoguelikeEntityIntegrationManager", false, "CreatePickup方法不存在");
                }

                var bindGameObjectMethod = typeof(RoguelikeEntityIntegrationManager).GetMethod("BindGameObjectToEntity");
                if (bindGameObjectMethod == null)
                {
                    return new ValidationResult("RoguelikeEntityIntegrationManager", false, "BindGameObjectToEntity方法不存在");
                }

                Log.Info("[RoguelikeEntityIntegrationValidator] ✓ RoguelikeEntityIntegrationManager 验证通过");
                return new ValidationResult("RoguelikeEntityIntegrationManager", true);
            }
            catch (Exception ex)
            {
                return new ValidationResult("RoguelikeEntityIntegrationManager", false, $"验证异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 验证组件兼容性。
        /// </summary>
        /// <returns>验证结果列表</returns>
        private static List<ValidationResult> ValidateComponentCompatibility()
        {
            var results = new List<ValidationResult>();

            try
            {
                // 验证PickupComponent
                var pickupComponentType = typeof(PickupComponent);
                if (pickupComponentType == null)
                {
                    results.Add(new ValidationResult("PickupComponent", false, "PickupComponent类型不存在"));
                }
                else
                {
                    // 检查PickupType枚举
                    var pickupTypeType = pickupComponentType.GetNestedType("PickupType");
                    if (pickupTypeType == null)
                    {
                        results.Add(new ValidationResult("PickupComponent.PickupType", false, "PickupType枚举不存在"));
                    }
                    else
                    {
                        results.Add(new ValidationResult("PickupComponent.PickupType", true));
                    }

                    // 检查关键方法
                    var setValueMethod = pickupComponentType.GetMethod("SetValue");
                    if (setValueMethod == null)
                    {
                        results.Add(new ValidationResult("PickupComponent.SetValue", false, "SetValue方法不存在"));
                    }
                    else
                    {
                        results.Add(new ValidationResult("PickupComponent.SetValue", true));
                    }

                    var getValueMethod = pickupComponentType.GetMethod("GetValue");
                    if (getValueMethod == null)
                    {
                        results.Add(new ValidationResult("PickupComponent.GetValue", false, "GetValue方法不存在"));
                    }
                    else
                    {
                        results.Add(new ValidationResult("PickupComponent.GetValue", true));
                    }
                }

                Log.Info("[RoguelikeEntityIntegrationValidator] ✓ 组件兼容性验证完成");
            }
            catch (Exception ex)
            {
                results.Add(new ValidationResult("ComponentCompatibility", false, $"验证异常: {ex.Message}"));
            }

            return results;
        }

        /// <summary>
        /// 验证系统集成。
        /// </summary>
        /// <returns>验证结果列表</returns>
        private static List<ValidationResult> ValidateSystemIntegration()
        {
            var results = new List<ValidationResult>();

            try
            {
                // 验证RoguelikeEntityWorldAdapter
                var adapterType = typeof(RoguelikeEntityWorldAdapter);
                if (adapterType == null)
                {
                    results.Add(new ValidationResult("RoguelikeEntityWorldAdapter", false, "RoguelikeEntityWorldAdapter类型不存在"));
                }
                else
                {
                    // 检查关键方法
                    var initializeMethod = adapterType.GetMethod("Initialize");
                    if (initializeMethod == null)
                    {
                        results.Add(new ValidationResult("RoguelikeEntityWorldAdapter.Initialize", false, "Initialize方法不存在"));
                    }
                    else
                    {
                        results.Add(new ValidationResult("RoguelikeEntityWorldAdapter.Initialize", true));
                    }

                    var updateMethod = adapterType.GetMethod("Update");
                    if (updateMethod == null)
                    {
                        results.Add(new ValidationResult("RoguelikeEntityWorldAdapter.Update", false, "Update方法不存在"));
                    }
                    else
                    {
                        results.Add(new ValidationResult("RoguelikeEntityWorldAdapter.Update", true));
                    }
                }

                // 验证RoguelikeEntityEventBridge
                var bridgeType = typeof(RoguelikeEntityEventBridge);
                if (bridgeType == null)
                {
                    results.Add(new ValidationResult("RoguelikeEntityEventBridge", false, "RoguelikeEntityEventBridge类型不存在"));
                }
                else
                {
                    // 检查关键方法
                    var initializeMethod = bridgeType.GetMethod("Initialize");
                    if (initializeMethod == null)
                    {
                        results.Add(new ValidationResult("RoguelikeEntityEventBridge.Initialize", false, "Initialize方法不存在"));
                    }
                    else
                    {
                        results.Add(new ValidationResult("RoguelikeEntityEventBridge.Initialize", true));
                    }

                    var onEntityCreatedMethod = bridgeType.GetMethod("OnEntityCreated");
                    if (onEntityCreatedMethod == null)
                    {
                        results.Add(new ValidationResult("RoguelikeEntityEventBridge.OnEntityCreated", false, "OnEntityCreated方法不存在"));
                    }
                    else
                    {
                        results.Add(new ValidationResult("RoguelikeEntityEventBridge.OnEntityCreated", true));
                    }
                }

                Log.Info("[RoguelikeEntityIntegrationValidator] ✓ 系统集成验证完成");
            }
            catch (Exception ex)
            {
                results.Add(new ValidationResult("SystemIntegration", false, $"验证异常: {ex.Message}"));
            }

            return results;
        }

        /// <summary>
        /// 输出验证结果。
        /// </summary>
        /// <param name="results">验证结果列表</param>
        public static void LogValidationResults(List<ValidationResult> results)
        {
            if (results == null || results.Count == 0)
            {
                Log.Warning("[RoguelikeEntityIntegrationValidator] 没有验证结果");
                return;
            }

            int successCount = 0;
            int failureCount = 0;
            int warningCount = 0;

            Log.Info("[RoguelikeEntityIntegrationValidator] ===== 验证结果报告 =====");

            foreach (var result in results)
            {
                if (result.IsValid)
                {
                    successCount++;
                    Log.Info($"[RoguelikeEntityIntegrationValidator] ✓ {result.ComponentName}: 验证通过");
                }
                else
                {
                    failureCount++;
                    Log.Error($"[RoguelikeEntityIntegrationValidator] ✗ {result.ComponentName}: {result.ErrorMessage}");
                }

                if (result.Warnings != null && result.Warnings.Count > 0)
                {
                    warningCount += result.Warnings.Count;
                    foreach (var warning in result.Warnings)
                    {
                        Log.Warning($"[RoguelikeEntityIntegrationValidator] ⚠ {result.ComponentName}: {warning}");
                    }
                }
            }

            Log.Info("[RoguelikeEntityIntegrationValidator] ===== 验证统计 =====");
            Log.Info($"[RoguelikeEntityIntegrationValidator] 总计: {results.Count} 项");
            Log.Info($"[RoguelikeEntityIntegrationValidator] 成功: {successCount} 项");
            Log.Info($"[RoguelikeEntityIntegrationValidator] 失败: {failureCount} 项");
            Log.Info($"[RoguelikeEntityIntegrationValidator] 警告: {warningCount} 项");

            if (failureCount == 0)
            {
                Log.Info("[RoguelikeEntityIntegrationValidator] 🎉 所有组件验证通过！");
            }
            else
            {
                Log.Warning($"[RoguelikeEntityIntegrationValidator] ⚠️ 有 {failureCount} 项验证失败，请检查相关组件");
            }
        }

        /// <summary>
        /// 运行完整的集成验证。
        /// </summary>
        public static void RunFullValidation()
        {
            Log.Info("[RoguelikeEntityIntegrationValidator] 开始运行完整的集成验证");
            
            var results = ValidateAllComponents();
            LogValidationResults(results);
            
            Log.Info("[RoguelikeEntityIntegrationValidator] 完整的集成验证运行完成");
        }
    }
}