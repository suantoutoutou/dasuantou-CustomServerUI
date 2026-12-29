# 蒜头 CustomServerUI 1.0.0 · SPT 5.0.x

**[下载玩家包 / Download v1.0.0](https://github.com/suantoutoutou/dasuantou-CustomServerUI/releases/download/v1.0.0/dasuantou-CustomServerUI-1.0.0.zip)** · [English](#english) · [发布说明](https://github.com/suantoutoutou/dasuantou-CustomServerUI/releases/tag/v1.0.0)

想让角色选择页、主菜单和左下角都显示自己的服名，直接安装客户端部分即可。想给朋友显示自定义地图名或简介，另装服务端部分。可单独使用，不依赖 Fika。

## 安装

关闭游戏和服务端。备份已有配置。先移走旧 Suantou.CustomUI 插件并停用旧 V4 启动脚本。不要与旧 SpecialServer 的地图文本覆盖同时使用。

- 玩家端将 BepInEx 合并至游戏根目录。DLL 位于 BepInEx/plugins/Suantou.CustomServerUI/。默认显示「蒜头special」。每个想显示服名的玩家都要装客户端并使用相同设置。不会改实际联机地址、房间名或账号。
- 服主把 SPT_Runtime 合并至服务端根目录。确认 SPT_Runtime/user/mods/Suantou.CustomServerUI/ 中有 DLL 和 config.json。默认地图文案全空，沿用原文。服务端不下发客户端显示名。
- 本机单人可同时解压两部分。无头客户端跳过界面补丁。

## 离线配置

解压后双击 CustomServerUI.html，无需联网。下载配置后手动覆盖目标文件，确认没有多出的 (1) 或 .txt 后缀。重启相应程序。编辑页不会自动读取电脑上的配置，改地图前先导入本版的完整 config.json。客户端编辑页每次以默认值打开。

1. 客户端文件 BepInEx/config/com.suantou.customserverui.cfg 首次运行自动生成，也可以用编辑页提前生成。ServerName 为 1 至 32 个 UTF-16 字符单位，建议短名。Menu、Selection、Corner 独立开关。General 下 Enabled = false 可关闭。只识别原版中、英文 PvE 区域标题，其他语言可能只替换左下角。
2. 服务端文件 SPT_Runtime/user/mods/Suantou.CustomServerUI/config.json 支持 DisplayName 和 Description。编辑器提供 ch、en、ru，其他本机存在的语言可按语言代码手动增加。名称最多 64，简介最多 2000 个 UTF-16 单位。空白不改，未知语言或缺失键跳过。服务端启动时在内存中替换，客户端重新登录后查看。只改引用该语言键的界面，不改任务、撤离条件或地图内部 ID。
3. 例如选择海关，中文名称填「蒜头海关」，简介填「沿河集合，过桥前等齐队友。」。切换其他地图后内容会保留到关闭页面。工厂昼夜、中心区不同版本、终点站与选图页需要分别填写。20 条包括变体，并非 20 张独立地图。

## 验证与卸载

服务端按 ~5.0.0 声明，以 SPT 5.0.0 编译。在隔离的 5.0.0 和 5.0.1 上与 ArenaQuestConverter、FastInsurance、QuestTextFix、FreePack、RaidTuner、SpecialProfile 同时启动。单机服务端各验证 20 条地图 × 2 种语言 × 2 个字段。另以 Fika Server 3.0.0 启动检查默认配置，未改地图文本。客户端使用本机 SPTushonka 5.0.1 互操作程序集编译，16 项纯逻辑测试通过。作者已确认本版实机测试成功。未单独确认实机所用补丁号和多人联机结果。其他补丁未逐一验证。

实机检查角色选择的 PvE 卡片、主菜单按钮及鼠标悬停、左下角版本标签。确认 BepInEx/LogOutput.log 出现 Installed 2 UI hooks（全开时）。改一张地图后检查服务端日志 [CustomServerUI] Active 和选图页。若看不到服名，检查是否有旧版冲突或其他翻译覆盖。

卸载时停服并关闭客户端，移走本模组的两个 Suantou.CustomServerUI 目录和对应 cfg，重启即可。无需修改存档。

## 从源码构建

使用 .NET 10 SDK，先运行一次自己的 SPT 客户端生成 interop。在源码目录运行以下命令，按需调整路径。

    dotnet build Client -c Release -p:GameRoot=E:/tkf
    dotnet build Server -c Release -p:SptRuntime=E:/tkf/SPT_Runtime
    dotnet run --project Tests -c Release

作者 suantoutoutou。许可与依赖见 LICENSE.md 和 THIRD_PARTY_NOTICES.md。


## English

Show your group's name on the PvE character card, the main menu button (including hover) and the version label. Hosts can also put meeting points or house rules in the map descriptions. Both modules work independently. Fika is optional.

| Goal | Install | Configuration |
| --- | --- | --- |
| Local PvE labels | Merge `BepInEx` into each player's game folder | `BepInEx/config/com.suantou.customserverui.cfg` |
| Shared map text | Merge `SPT_Runtime` into the host installation | `SPT_Runtime/user/mods/Suantou.CustomServerUI/config.json` |

Close the game and server, back up your settings and remove legacy Suantou.CustomUI or V4 hooks. Extract the player ZIP. Open `CustomServerUI.html` locally, export the desired settings, copy them to the paths above and restart. Import your current complete map JSON before editing. The client form always starts from defaults.

- **Client** — The default label is 蒜头special. English and Simplified Chinese PvE titles are recognized. Other languages may only show the corner label. Each player controls their own label. The network address and lobby name stay unchanged.
- **Server** — Blank fields keep the original text. The editor covers 20 entries including map variants, with Chinese, English and Russian fields. Changes apply to localized display strings in memory. Map IDs, raid rules and saves stay unchanged.
- **Removal** — Stop the game and server. Remove the two mod folders and the client CFG, then restart.

Server built against SPT 5.0.0. Startup checked on 5.0.0 and 5.0.1 with and without Fika Server 3.0.0. Client compiled against SPTushonka 5.0.1. The author confirmed an in-game test. Multiplayer gameplay and other patch versions have not been independently verified.

[License](LICENSE.md) · [Dependencies and AI assistance](THIRD_PARTY_NOTICES.md)
