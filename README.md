# Color Sort: Prism Grove

英文商店名暂定 Color Sort: Prism Grove，工程名 ColorSortPrismGrove。英语为默认语言，发行范围排除中国大陆。未在 App Store Connect 注册名称或设置地区。
一套独立的竖屏 iPhone 色块收集游戏。当前交付为开发启动包，包含 Unity 工程、规则核心、发行数据与测试，尚未制作可发布的游戏场景。

## 开发入口
1. [完整 PRD](Docs/01%20游戏完整产品需求文档%20PRD.md)
2. [关卡与自动求解](Docs/02%20关卡生成算法与自动求解器设计.md)
3. [玩家分档](Docs/03%20动态难度%20DDA%20与玩家分层设计.md)
4. [广告与远程配置](Docs/04%20广告变现策略与远程配置设计.md)
5. [经济与道具模拟表](Docs/05%20金币经济与道具数值模拟表.html)
6. [美术与交互](Docs/06%20美术资源清单与交互动效规范.md)
7. [Unity 与提审任务](Docs/07%20Unity%20技术架构与开发任务拆分.md)

## 第一个开发日
用 Unity Hub 打开 Unity 目录，保留同级 Tests。运行 Garden → Verify campaign。以 Design 中图册的 V2 第 1 关标准档实现点击移动，再用第 12 关检查补给。Tools 里有离线试玩和批量生产工具。图册同时保留 V1 历史题，仅 V2 属于本项目。经济表与图册使用浏览器打开。

运行 node Tests/Reference/接入自测.cjs 复核参考经济和推进。运行 python3 Tests/verify.py Tests/Reference/工作包.json 检查三档守恒。更新发行内容时同步工作包与主线，使用 node Tools/export.cjs 从未校准的首版工作包生成路径夹具。校准排序改变时按发行 ID 匹配路径，勿仅按旧数组顺序。
