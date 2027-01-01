# Unity 工程与发布计划
工程目录 Unity。已用本机 Unity 6000.7.1f1 创建，包含 iOS 支持模块、Resources/Campaign.json、Garden/Board.cs 及 Editor/Verify.cs。编辑器菜单 Garden → Verify campaign 在本次基准内容上核验 3,000 个棋盘的 51,447 步。工程需要与同级 Tests 目录一起保留。当前没有可玩的 Unity 场景、发行签名或上线账号配置。

## 建议分层和工单
|顺序 / 角色|任务及输入|完成标准|
|---|---|---|
|P0-01 客户端|Boot 读取 Resources.Load&lt;TextAsset&gt;("Campaign")，JsonUtility.FromJson&lt;Campaign&gt;，检查 version、关号和三档，创建 Session|首关 new Board(level)，Move(0,3) 返回 2。Tests/paths.tsv 全量通过|
|P0-02 客户端|从 Tests/Reference/session.cjs 移植 Profile、Attempt、Wallet 与 SaveRepository|无道具通关 5 关余额 435，全部通关 39240。重试不补库存，跨启动不重复发奖|
|P0-03 UI|UGUI + TMP，Boot、Garden、Play 三个场景，Result 与 Pause 用叠层。实现点击和拖动|使用 06 资产，暗块不漏色，播放中不吃双输入，窄屏可到达所有列|
|P0-04 算法|移植 rules.cjs 中的 solve、use、quote。提示用快照在工作线程计算，回主线程核验 attemptId 和 moveRevision|局面已变或超时丢弃结果，不扣费。回退跨补给正确|
|P0-05 系统|按 03 移植选档和重开。按 01 实现新手、章节、结局、设置与中英语种|用三连胜与两次失败轨迹验收，飞行模式可通关|
|P1-06 数据|埋点适配器、同意状态、去重及离线队列|测试账号不进生产样本，首局 CSV 能被工具导入|
|P1-07 商业化|延期。当前版本不接入广告，仅保留 Docs/04 的抽象接口约定|无广告版独立发行；后续版本重新评审供应商、隐私和远程配置|
|P0-08 QA / 发行|iOS 真机、TestFlight、隐私与商店元数据|下方发布门禁全通过，运营签字后提交|

逻辑层只依赖纯 C# 类型，表现层读取变化前后快照。磁盘采用 Application.persistentDataPath 下带版本的 JSON，先写临时文件、校验再原子替换，保留上次成功副本。每次有效移动、道具使用、重开、领奖都保存。失败返回原状态。关卡内容版本初值 jade-26.1，修改后递增。先完成 12 关纵向样例再扩到 1,000 关。

## iOS 提审门禁
1. 在 Unity Hub 添加 Unity 目录。切换 iOS，核对 iPhone、竖屏、最低 iOS 16、IL2CPP、ARM64、Metal 和场景清单。Xcode 工程导出到 Unity 目录之外。产品名暂定；Company、Bundle ID、Apple Developer Team、证书与描述文件需由发行主体确定。上传前确保 App Store Connect 与 Xcode 的 Bundle ID 一致。版本先用 1.0.0 / build 1。
2. 本机 Xcode 27.3、iPhoneOS SDK 27.3。按 [Apple 提交要求](https://developer.apple.com/news/upcoming-requirements/) 在归档日重新核对最低工具链。模拟器和 Editor 不代替真机。至少覆盖低内存机、刘海和灵动岛设备，检查冷启动、发热、后台强杀、恢复、通知打断、无网及广告退出。
3. [审核指南](https://developer.apple.com/app-store/review/guidelines/) 重点核对 2.1 完整性、2.3 元数据、2.5.18 广告、4.1 原创、5.1 隐私。使用实际构建的截图。填写年龄分级、广告、内容权利、加密出口信息、支持 URL、隐私政策 URL、审核联系人与备注。无账号不要求审核登录。若以后卖数字商品，另行按 3.1.1 评审 IAP。
4. 核查实际 Unity、插件与 SDK 数据清单。对照 [第三方 SDK 要求](https://developer.apple.com/support/third-party-SDK-requirements/) 检查隐私清单、签名、Required Reason API 理由与归档隐私报告。App Privacy 声明覆盖第三方。涉及跨应用跟踪前获取 ATT 同意，拒绝不降级核心玩法。无跟踪设计仍需审核 SDK 默认行为。
5. 发行范围明确排除中国大陆。在 App Store Connect 逐项勾选目标市场，保存后复查中国大陆未被选中。默认语言为英语。商店名使用 Color Sort: Prism Grove，Unity 产品名使用 Color Sort - Prism Grove，避免文件名中的冒号。其他地区核查相应税务、广告和消费者要求。
6. Archive → Validate → TestFlight 内测 → 外测反馈 → 修复阻断项 → 提交审核。发布前不得带测试广告、假按钮、开发入口或未配置的商业功能。广告未就绪时移除入口并保持关闭。
