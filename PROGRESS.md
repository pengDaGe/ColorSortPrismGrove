# Prism Grove · 开发进度

## 里程碑与验收
- [x] 新拖拽规则回归（取代下方旧版路径统计）：已修复 8 个变体，Unity 全量回放 3000/3000 无道具通关，59740 步。动态主线 1000 关 24027 步，余额 39240。前 12 关纯拖拽 164 步。详见 Tests/拖拽规则验证.md。
- [x] 确认原始工程 Git 基线 47e7255、V2 发行数据、英文默认、海外发行范围。
- [x] 12 关验收。Unity 6000.7.1f1 批模式编译通过。编辑器测试在 Play 场景向输入处理函数交替发送点选和拖动，共 141 步，按结果按钮进入第 12 关末尾，余额 700。覆盖第 12 关冰封、补给、跨补给撤回，重开、掉档、存档恢复、损坏回退及结算防重。尚未在物理触摸屏验证。
- [x] 英文 HUD、独立玻璃片和温室背景、离线提示、四种道具、挑战奖励。第一阶段合并为一个 Play 场景和多个面板，避免切换场景丢失局内状态。
- [x] 通过首批提交 0f29c56 后解除 12 关限制。原始验证器覆盖全部 3,000 个棋盘 51,447 步。动态分档连续无道具通关 1,000 关共 21,308 步，余额 39,240，终点不进入第 1,001 关。
- [x] Mac 试玩版已构建并启动。本机成功生成离线存档。Unity 已导出 Xcode 工程并通过通用 iPhone Debug 无签名编译，主程序最低 iOS 16.0，SDK 27.3，iPhone 竖屏。两个平台构建报告均包含一份 Campaign，未见测试包或答案。
- [x] 1.1.0 (2) 已通过签名并安装到 iPhone 15 的独立 Grove QA 版本。实机按程序驱动输入和合成局面测帧，未替代人工体验测试。常规 iOS Debug 版完成无签名编译。未提交商店。
- [x] 原创玻璃质感、整组拖动与预览、飞行与粒子、声音与 iOS 触感、花园和 40 章画廊。已修复首次生成纹理底部重影。
- [x] 当前版本明确移除广告 SDK、原生广告插件、远程广告配置和广告 UI；保留后续商业化的文档边界与代码扩展点。

## 验证入口
- [x] 对局布局迭代：顶部空白收集格依次显示收集真色，棋盘上端显示当前列顶色，采用悬挂式玻璃排列。补给队列隐藏，收集后从右侧滑入原位。拖动保留原玻璃尺寸，四种道具直接使用并按原规则扣费。3,000 个棋盘及前 12 关输入回归通过。
- [x] 2027-01-01 首页精简为当前花园位置，移除 Collection 入口及章节翻页，金色 Play / Resume / Results 显示当前关号。完成后展示最终章节与全通状态。全主线回归和首页点击测试通过。
- [x] 2027-01-01 最新 QA 构建在正常温度 iPhone 15 上完成 720 帧短测，三段平均 60.1 FPS，详见 Docs/08。仍需长局与人工触感验收。
- 关闭编辑器后在项目根目录运行 unity run Unity -- -nographics -executeMethod Garden.BuildGarden.Full 。预期日志有 GARDEN_OK、SESSION_OK、INPUT_ROUTE_OK、GARDEN_UI_OK、GARDEN_RELEASE_DATA_OK。输入为合成按下、拖动、抬起事件，不代替系统触控测试。Editor 校验从项目外层读取 Tests/paths.tsv，正式游戏只读 Resources/Campaign。
- 构建 Mac 与 iOS 分别使用 unity build Unity --target StandaloneOSX --execute-method Garden.BuildGarden.Preview 和 unity build Unity --target iOS --execute-method Garden.BuildGarden.BuildIOS。先备份需要保留的本地 Builds 产物与 Xcode 设置。
- Tools/DrawGarden.cjs 使用 sharp 渲染原创矢量图。美术已入库，正常开发无需运行生成器。

## 后续事项
- [ ] 审核正式产品名称、发行主体、Bundle ID、签名和 App Store Connect 地区。
- [ ] 在真机复核安全区、系统中断、性能、触感与 VoiceOver。
- [ ] 将暂用的 Prism Grove Studio 和 com.pengdage.prismgrove 换成发行方确认的信息，复核图标压缩质量。Xcode 构建中 Unity IL2CPP 子步骤传入 -mios-version-min=11.0 并出现 libc++ 警告，最终程序经 vtool 确认为 16.0。发布前复核 Release 构建。
- [ ] 冷机长局及温控切换测试，正式隐私政策与支持入口。后续版本若决定商业化，再单独评审广告 SDK、同意表单、广告填充、回调和远程配置。

