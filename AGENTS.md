# Project

用于实习作品集的类《戴森球计划》自动化工厂游戏 demo（Unity 6）。

## 引擎与工具链

- Unity `6000.7.0f1`（见 `ProjectSettings/ProjectVersion.txt`）；编辑器与 URP 版本已锁定，升级会影响全部序列化资产，需用户确认后再改。
- 渲染：URP 17.7.0，PC / Mobile 质量档各绑定一套管线资产（见 `ProjectSettings/QualitySettings.asset`）。
- 输入：新 Input System 6.7.0（`activeInputHandler: 1`，仅新输入系统）。
- UI：uGUI 2.7.0。
- 编辑器操作可由 Unity MCP 包 `com.coplaydev.unity-mcp`（经 OpenUPM 安装）驱动；会话提供对应 MCP 工具时，优先用其操作场景、组件并读取 Console。

## 目录边界

- 仓库父目录下的网课视频、字幕、压缩包及附带素材是学习参考，不属于本项目；不要修改或纳入版本控制。
- `实习notes.md` 是用户个人实习准备资料；不要阅读或引用它，也不要把它当作实现计划、需求或决策依据。
- `Library/`、`Temp/`、`Logs/`、`UserSettings/` 是 Unity 生成的目录，不作为源码依据，也不提交。

## 资产约定

- `.meta`、场景、预制体与 `.asset` 通过 Unity 编辑器（或 Unity MCP）创建、移动、改名和删除；不要手改序列化 YAML，也不要单独移动或删除 `.meta`。
- `Assets/Materials/` 下的模型 FBX 使用外部材质 `Material*.mat`（BaseMap 指向 `003 Palette.png`），靠 ModelImporter 的外部对象映射保持；新增或替换模型时沿用该映射，不要回退到 FBX 内嵌材质。
- UPM 依赖通过 `Packages/manifest.json` 管理；不要修改 `Library/PackageCache` 或包内的第三方源码。

## 验证

- 项目暂无 CI 和命令行测试入口。
- 每次改动后在 Unity 编辑器中确认脚本编译通过、Console 无报错，并验证改动涉及的场景/资产在 Play Mode 下可正常加载与运行。
