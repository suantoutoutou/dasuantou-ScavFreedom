# 蒜头 ScavFreedom 1.0.0 · SPT 5.0.x

[下载安装包 / Download v1.0.0](https://github.com/suantoutoutou/dasuantou-ScavFreedom/releases/download/v1.0.0/dasuantou-ScavFreedom-1.0.0.zip) · [Release notes](https://github.com/suantoutoutou/dasuantou-ScavFreedom/releases/tag/v1.0.0)

玩家 Scav 默认零冷却。正常结算、转移物资并返回主菜单后，即可再次选择 Scav。仍需正常结束战局，组队准备、地图条件和服务器加载流程不变。

## 安装

1. 关闭游戏和 SPT 服务端。把安装包中的 SPT_Runtime 合并至游戏根目录。Fika 只需服主在 SPT 服务端安装，客户端和无头端不用装。
2. 检查 SPT_Runtime/user/mods/Suantou.ScavFreedom/ 下同时有 Suantou.ScavFreedom.dll 和 config.json。无需修改存档或新建角色。
3. 启动服务端，确认出现 [ScavFreedom] Zero timer hooks active. 和 Scav cooldown: 1500 -> 0 seconds. 初始值随其他设置可能不同。玩家重新登录后生效。
4. 实机验证建议用 Scav 完成一次战局，在结算后立即再次选择 Scav。若有冷却，检查是否出现 Timer patch incomplete、No changes applied 或其他模组覆盖。

## 配置

默认 config.json 如下，改完重启服务端。

    {"Enabled": true, "ScavCooldownSeconds": 0}

- 0 秒时会清除新生成的玩家 Scav 冷却，包括 SPT Developer 的固定等待时间。登录时对返回给客户端的 Scav 副本清除旧倒计时，不直接编辑存档文件。
- 正整数仅设置基础秒数，例如 60。Fence、藏身处加成及 Developer 特例照常生效。已有倒计时不会按新秒数重算。
- Enabled 设为 false 可禁用。缺少配置、格式错误或负值时跳过修改。不要同时使用其他控制 Scav 冷却的模组。
- 卸载时停服并移走 Suantou.ScavFreedom 目录，重启后新生成的 Scav 恢复原有规则。

## 测试范围

服务端目标 ~5.0.0，使用 SPT 5.0.0 引用编译。在隔离的 SPT 5.0.0 与 5.0.1 服务端上，分别验证单机及 Fika Server 3.0.0 启动、基础值读回、补丁注册和模拟角色数据。作者已确认本版实机测试成功。实机所用补丁号和多人联机结果未单独确认，其他补丁未逐一验证。

## English

Play another Scav raid as soon as you finish the normal post-raid screens and loot transfer. PMC and AI settings are unchanged.

1. Stop the game and server. Download the **release ZIP** and merge its `SPT_Runtime` folder into the game root. With Fika, install only on the SPT server.
2. Restart and sign in again. The default of zero clears existing timers in the Scav data returned to clients and removes new cooldowns, including the Developer timer.
3. For a shorter wait instead, set `ScavCooldownSeconds` in `SPT_Runtime/user/mods/Suantou.ScavFreedom/config.json` to a positive integer and restart. Normal modifiers and Developer rules still apply. Existing timers are not recalculated.
4. To uninstall, stop the server, remove the mod folder and restart. Avoid other Scav timer mods.

Built against SPT 5.0.0. Server startup and simulated profile checks passed on 5.0.0 and 5.0.1 with and without Fika Server 3.0.0. The author confirmed in-game success. The exact game test patch and multiplayer behavior were not separately confirmed.

## Build

Use .NET 10 and your own SPT installation. Run from the source directory.

    dotnet build -c Release -p:SptRuntime=E:/tkf/SPT_Runtime

作者 suantoutoutou（蒜头）。许可和依赖见 LICENSE.md 及 THIRD_PARTY_NOTICES.md。
