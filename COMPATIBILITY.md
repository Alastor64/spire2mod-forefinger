# 食指兼容版本记录

| 项目 | 当前迁移目标 |
| --- | --- |
| 实际开发及启动测试 | 杀戮尖塔 2 `public-beta` v0.115.0，游戏提交 `5b7e59a8` |
| API 基线 / 模组最低游戏版本 | 0.114.0 / 0.114.0 |
| RitsuLib 编译包 / 运行时 | STS2.RitsuLib 0.6.26 / STS2-RitsuLib 0.6.26 |
| 上游版本 | [v0.6.26 正式发布](https://github.com/BAKAOLC/STS2-RitsuLib/releases/tag/v0.6.26)，提交 `89fb9c18169d30e405c6758cb1411ec150d55e19` |

[上游兼容配置](https://github.com/BAKAOLC/STS2-RitsuLib/blob/v0.6.26/build/RitsuLib.Compatibility.props) 明确说明 v0.115.0 使用 0.114.0 基线。运行时选择该基线符合预期。

## 复现构建

将同一正式发布的以下附件放在 `_ref/RitsuLib/0.6.26/`。该目录不提交到 Git。

| 文件 | SHA256 |
| --- | --- |
| `STS2.RitsuLib.0.6.26.nupkg` | `0b423e9f18675e05eeff90620dcb88fcbd10509209ce2fed184c4ebd8e80fe95` |
| `STS2.RitsuLib.0.6.26.github.zip` | `3537ad93f6a691949dce880ffe59d9c1d17d518ddd858ec7fc8d33af56bb5202` |

1. 校验两个文件。游戏运行时需独立安装完整 ZIP 内容，清单位于 `mods/STS2-RitsuLib/mod_manifest.json`，保留 `shared/`、`compat/0.114.0/` 和资源文件。
2. 在本机 `local.props` 中设置 `Sts2Dir`。项目通过 `NuGet.Config` 从上述目录读取 RitsuLib，Debug 和 Release 分别使用 `packages.lock.json` 和 `packages.Release.lock.json`。
3. 运行 `./build.ps1 -Configuration Debug`，检查版本、编译、重新打包并部署食指。日常构建不会安装或覆盖 RitsuLib。

## 迁移验证

已在 v0.115.0 进入主菜单，食指的 12 个补丁和 58 项自动注册全部成功。尚待游戏内战斗和联机验收，确认通过后再打版本标签。
