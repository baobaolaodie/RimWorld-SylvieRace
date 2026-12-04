# 更新日志

本文件是 SylvieRace 的版本历史，也是 GitHub Release 正文的来源。
README 只保留本文件链接；发布前在对应版本段落更新。

## [1.0.6] - 2026-12-05

自 v1.0.5 以来，SylvieRace 完成 RimWorld 1.7 支持与 Combat Extended 1.7 动画适配，并把正式版日志收敛到低频 Info。

### 新增

- **RimWorld 1.7 支持** — 新增 1.7 程序集与 LoadFolders，适配 Harmony 3、1.7 渲染节点与 JobDriver 反射。
- **Combat Extended 1.7 动画时钟** — 瞄准使用 CE `Verb.WarmupTime`；冷却按 `Stance_Cooldown` 进度播放瞄准帧；装填按 `JobDriver_Reload` 进度驱动弹匣/子弹与 30 tick 循环汗水。
- **日志分级** — Release 只保留 Warning/Error + 启动/CE/存档迁移 Info；完整诊断放在 Debug 构建。

### 修复

- 修复 1.7 LoadFolders 根路径、CE 补丁结构、猫耳刷新与 JobDef 翻译。
- CE 冷却期间不再重复绘制弹匣/子弹。
- CE 1.7 装填脸部使用 confused 表情，并复用汗水循环。

### 变更

- 屠宰产物与普通人肉一致，不再生成单独的「希尔薇肉」；肉质单价随人类肉标准调整为 0.8。
- 1.6/1.7 双版本 Release 产物入库，版本号只在 README 声明。

## [1.0.5] - 2026-09-21

### 修复

- 修复新生成的希尔薇没有头发、以光头造型出现的问题。
- 原因是游戏发型选择机制与种族专属发型不兼容，可选发型被全部排除；空列表时游戏直接使用光头且不提示。
- 改为在生成完成后由本 Mod 指定发型，在凌乱短发、丝带发型、长发中随机选择；已有正常发型时不改动。

## [1.0.4] - 2026-03-28

### 修复

- 修复事件触发时商队疯狂来访但希尔薇不生成的问题。
- 调整事件顺序：先验证并生成希尔薇，成功后再生成商队；任一步失败则回滚并返回失败。

## [1.0.3] - 2026-03-26

### 新增

- 派系选择扩展：支持任何拥有商队贸易者的非敌对派系，自动排除商会、敌对与隐藏派系；新增 `SylvieFactionValidator` 集中验证。
- 种族正确性保证：生成后验证种族，错误则销毁重生成（最多 5 次）。
- 猫耳渲染系统重构：改用 PawnRenderNode，猫耳作为 Head 子节点继承变换矩阵，兼容修改 Pawn 位置的动画 Mod。

### 修复

- 修复猫耳渲染导致的 NullReferenceException。

## [1.0.2] - 2026-03-22

### 修复

- 修复 `Patch_Pawn_SpawnSetup` 对所有 Pawn 触发组件注册的问题；只有 Sylvie 种族执行注册，减少非目标 Pawn 的警告与开销。
- 修复 Sylvie Pawn 手术列表无法显示；在 `Sylvie_Race.xml` 添加 `<humanRecipeImport>true</humanRecipeImport>`，解决手术按钮无选项报错。

## [1.0.1] - 2026-03-22

### 修复

- 存档版本控制：新增 `saveDataVersion`，支持数据迁移。
- 为 `SylvieCatEarComp`、`SylvieCooldownTracker` 添加 `PostExposeData`，确保组件状态保存与恢复。
- 使用 `LetterMaker.MakeLetter` 修复 `ChoiceLetter_SylvieOffer` 的 Load ID 冲突。
- 在 `LoadedGame` 中延迟注册组件，修复读档后组件不显示。
- 新增 `SylvieStaticDataManager` 清理静态字典，避免内存泄漏。
- 增加死亡与 null 检查，防止失效 Pawn 引用；组件匹配改用类型名称，提高跨版本兼容性。
- 支持将 Mod 中途加入已有存档，并为已有 Sylvie 注册组件。

## [1.0.0] - 2026-03-22

### 变更

- 正式发布到 Steam 创意工坊。

## [0.0.6] - 2026-03-21

### 新增

- 新增寻求抚摸功能：希尔薇殖民者会主动寻求他人抚摸，触发受年龄、状态、冷却等条件限制。
- 心情效果：希尔薇 +10，抚摸者 +6/+8；社交关系基础 +10，希尔薇心情低于 30% 时额外 +5；冷却 6 小时。

### 变更

- 轨道贸易商名称改为「奥蕾莉亚的服装店」/「Aurelia's Clothing Boutique」。
- 新增 `SylvieComponentRegistry`、`SylvieAnimationRegistry`、`SylvieAnimationHelper`，重构 `Patch_Stance_Warmup` 与 `Patch_ResearchAnimation`，提取 `SylvieAimingTracker`。

### 修复

- 修复 steampunk 服装翻译大小写问题。

## [0.0.5] - 2026-03-15

### 新增

- 新增蒸汽朋克服装：锐利/钝器护甲 1.1、耐久 200 HP、瞄准延迟 -15%、全局工作速度 -40%，多层 OnSkin/Middle/Shell。
- 新增 Lovin 动画：6 帧动态表情、sweat1-3 汗水、confused 眉形、眼球移动、tongue_out 嘴形，priority 10600。
- 新增研究动画：8 帧眼睛循环、动态猫耳、gloomy 情绪贴图，猫耳渲染层级 74f。
- 新增进食动画：lookdown 眼睛、eating1-3 嘴形、头部偏移动画。
- 新增冷却动画：sweat1-3、magazine、bullet_insert1-3、bullet1-5；West 翻转 east 贴图，North 无贴图则不显示。

### 变更

- 冷却动画嘴形改用 `m_shape`，与瞄准动画共享；删除多余 `CooldownOverlayType.xml`。
- 提取常量到 `SylvieConstants`，新增 `IsSylvieRace`，减少魔法数字与硬编码。
- 动态表情目录按 Animations/Types/Shapes 分类。

### 修复

- 修复 CS8602 空引用警告。
- 调整 Sweat 渲染层级到 61f，避免被头发遮挡；修正偏移与 `headSizeFactor` 缩放。
- 修复 tear/crosshair 概率不渲染：给 `Sylvie_CooldownOverlay` 添加 `probability=0`。
- 修复动态表情 NullReferenceException：TypeDef 保留 raceName，动画定义移除 raceName。
- 修复瞄准/冷却动画眼球替换、元素位置偏移与贴图缩放。

## [0.0.4] - 2026-03-11

### 新增

- 瞄准动画系统：远程武器瞄准时显示眉毛、嘴巴、眼睛、准星动画。
- 新增丝带发型、长发、西装下装、护士服（含紧急治疗技能），部分服装带特殊效果。
- 希尔薇加入殖民地 5 日后获得「初始创伤」Hediff，需要持续医疗照顾治愈。

### 变更

- 服装种族限制改用 HAR 原生 `raceRestriction`，移除 Harmony 补丁。
- 添加中英文翻译与名字翻译支持。

### 修复

- 修复创口贴/泳装 Belt 层渲染；修复 HediffDef 配置、可空性警告与贴图路径问题。

## [0.0.3] - 2026-03-03

### 新增

- 添加希尔薇专属名字系统：所有角色统一为 Sylvie/希尔薇 + 随机姓氏。
- 添加面部/身体伤痕纹身，生成时自动获得。
- 完善中英文翻译。

### 变更

- 语言目录由 `SimplifiedChinese` 重命名为 `ChineseSimplified`。
- 所有 defName 添加 `SylvieRace_` 前缀，Defs 中文文本改为英文。
- 重命名多个定义以符合命名规范。

### 修复

- 修复名字翻译、种族名称显示；验证希尔薇只能通过事件生成。

## [0.0.2] - 2026-03-03

### 新增

- 添加前置依赖 [NL] Facial Animation - Experimentals。
- 尝试添加自定义服装类别「希尔薇衣服」，供储存区筛选。

### 修复

- 尝试修复 XML 编码损坏、贸易商不出售服装、SpringFestivalHeadwear 重复 thingCategories、服装无法被储存区识别。
- 尝试禁用服装制作配方，让服装只能通过贸易商获得。

### 变更

- 重构 Defs 文件结构，按类型分离；补充服装定义缺失字段；移除种族定义中的冗余特性屏蔽。

## [0.0.1] - 2026-03-02

### 新增

- 初始预发布版本：希尔薇种族定义、奴隶商人事件、19 种专属服装、轨道服装贸易商、动态表情支持。

### 修复

- 修复动态表情无法加载（目录结构重组）与服装生成到其他种族（apparel.tags 限制）。
