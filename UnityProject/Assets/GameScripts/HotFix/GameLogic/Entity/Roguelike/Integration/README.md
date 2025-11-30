# Roguelike Entity 集成适配器

本文档介绍了Roguelike Entity模块与现有Roguelike系统的集成适配器的使用方法。

## 概述

集成适配器包含以下核心组件：

1. **RoguelikeEntityWorldAdapter** - EntityWorld与现有Roguelike系统的集成适配器
2. **RoguelikeEntityEventBridge** - Entity系统事件与现有Roguelike事件的桥接器
3. **RoguelikeIntegrationTest** - 集成功能测试类

## RoguelikeEntityWorldAdapter

### 功能
- 负责EntityWorld与现有Roguelike系统的集成
- 在RoguelikeBattleSystem的生命周期中管理EntityWorld
- 注册所有Core和业务系统
- 提供EntityWorld的更新调用
- 设置系统执行顺序
- 初始化所有系统

### 使用方法
```csharp
// 创建适配器
var adapter = new RoguelikeEntityWorldAdapter();

// 初始化适配器
adapter.Initialize();

// 更新适配器（在Update中调用）
adapter.Update(deltaTime);

// 清理适配器
adapter.Cleanup();
```

### 主要方法
- `Initialize()` - 初始化适配器
- `Update(float deltaTime)` - 更新实体世界
- `FixedUpdate(float fixedDeltaTime)` - 固定时间步长更新
- `LateUpdate(float deltaTime)` - 延迟更新
- `GetSystem<T>()` - 获取系统
- `CreateEntity(int entityType)` - 创建实体
- `GetEntity(int entityId)` - 获取实体
- `DestroyEntity(int entityId)` - 销毁实体
- `GetAllEntities()` - 获取所有实体
- `Cleanup()` - 清理适配器

## RoguelikeEntityEventBridge

### 功能
- 监听Entity系统事件
- 转换为RoguelikeEventDefined事件
- 发送给UI和其他系统
- 实现事件转换方法

### 使用方法
```csharp
// 创建事件桥接器
var eventBridge = new RoguelikeEntityEventBridge();

// 初始化事件桥接器
eventBridge.Initialize(entityWorld);

// 发送实体创建事件
eventBridge.OnEntityCreated(entity);

// 发送实体销毁事件
eventBridge.OnEntityDestroyed(entity);

// 发送实体伤害事件
eventBridge.OnEntityDamage(sourceId, targetId, damage);

// 清理事件桥接器
eventBridge.Cleanup();
```

### 主要方法
- `Initialize(EntityWorld entityWorld)` - 初始化事件桥接器
- `OnEntityCreated(IEntity entity)` - 处理实体创建事件
- `OnEntityDestroyed(IEntity entity)` - 处理实体销毁事件
- `OnEntityDamage(int sourceEntityId, int targetEntityId, float damage)` - 处理实体伤害事件
- `OnEntityHeal(int entityId, int healAmount)` - 处理实体治疗事件
- `OnProjectileHit(int projectileEntityId, int targetEntityId, float damage)` - 处理投射物命中事件
- `OnPlayerHealthChanged(int entityId, int currentHp, int maxHp)` - 处理玩家血量变化事件
- `Cleanup()` - 清理事件桥接器

## RoguelikeIntegrationTest

### 功能
- 测试Entity模块与现有Roguelike系统的集成功能
- 验证适配器的正确性
- 提供调试和测试工具

### 使用方法
1. 将RoguelikeIntegrationTest组件添加到GameObject上
2. 在Inspector中点击"开始集成测试"按钮开始测试
3. 观察控制台输出的测试日志
4. 点击"停止集成测试"按钮停止测试

### 测试内容
- 适配器初始化测试
- 实体创建测试（玩家、敌人、投射物）
- 系统功能测试
- 事件桥接测试

## 集成到现有系统

### 修改RoguelikeBattleSystem

RoguelikeBattleSystem已经修改为支持Entity模块，主要变更：

1. 添加了RoguelikeEntityWorldAdapter的引用
2. 在Initialize方法中初始化适配器
3. 在Update方法中调用适配器的Update
4. 在Cleanup方法中清理适配器

### 注意事项

1. **命名空间问题**：由于编译器暂时无法找到Integration命名空间，当前RoguelikeBattleSystem中使用临时方案直接创建EntityWorld。待命名空间问题解决后，可以恢复使用RoguelikeEntityWorldAdapter。

2. **事件系统**：EntityWorld目前没有直接的事件系统，事件桥接器通过手动调用来实现事件转换。

3. **系统优先级**：系统执行顺序通过SystemOrderConfig配置，确保系统按正确的顺序执行。

## 系统执行顺序

系统按以下阶段和优先级执行：

1. **初始化阶段** (Priority: 0)
2. **输入处理阶段** (Priority: 100)
   - PlayerInputSystem
3. **逻辑更新阶段** (Priority: 200)
   - MoveSystem (Priority: 210)
   - EnemyAISystem (Priority: 220)
   - AutoAttackSystem (Priority: 230)
   - ProjectileSystem (Priority: 240)
4. **物理模拟阶段** (Priority: 300)
5. **变换同步阶段** (Priority: 400)
   - TransformSyncSystem
6. **动画更新阶段** (Priority: 500)
7. **渲染准备阶段** (Priority: 600)
8. **清理阶段** (Priority: 700)
   - EntityCleanupSystem
9. **延迟更新阶段** (Priority: 800)

## 最佳实践

1. **生命周期管理**：确保在适当的时候初始化和清理适配器
2. **错误处理**：使用try-catch块处理可能的异常
3. **性能考虑**：避免在Update中进行大量计算
4. **日志记录**：使用Log类记录重要操作和错误信息
5. **测试验证**：使用RoguelikeIntegrationTest验证集成功能

## 故障排除

### 常见问题

1. **命名空间找不到**：检查文件路径和命名空间定义是否正确
2. **系统注册失败**：确保系统类实现了正确的接口
3. **事件不触发**：检查事件桥接器是否正确初始化
4. **实体创建失败**：确保EntityWorld已正确初始化

### 调试技巧

1. 使用RoguelikeIntegrationTest进行功能验证
2. 查看控制台日志了解详细错误信息
3. 使用断点调试关键方法
4. 检查实体和系统的状态

## 未来改进

1. **完善事件系统**：为EntityWorld添加完整的事件系统
2. **性能优化**：优化实体和系统的更新性能
3. **扩展功能**：添加更多的集成适配器功能
4. **文档完善**：提供更详细的API文档和示例