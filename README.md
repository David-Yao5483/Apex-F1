# Apex F1

Apex F1 是一款面向 F1 车迷的 Windows 桌面应用。你可以在同一个窗口查看下一站什么时候开跑、上一站谁拿了冠军、车手和车队目前排第几，也可以浏览新闻、视频和观赛入口。

[下载 Apex F1 v0.1.0](https://github.com/David-Yao5483/Apex-F1/releases/tag/v0.1.0)

## 主要功能

| 栏目 | 功能说明 |
| --- | --- |
| 新闻 | 展示近期 F1 官网文章和 Bilibili「F1赛事资讯」公开合集中的视频。点击条目可在应用内打开原文或视频页面。 |
| 积分榜 | 展示 2026 赛季车手与车队的排名及积分。将鼠标悬停在车队榜的队徽上，可查看该车队的领队资料（如有）。 |
| 赛历 | 展示 2026 赛季各分站的比赛日期，并在列表上方标出下一站。打开分站详情后，各比赛环节的时间按 Windows 当前时区显示。 |
| 赛果 | 展示已完赛分站的正赛结果，并在列表上方显示最近一站。分站详情默认打开正赛成绩，可按该站的赛制切换练习赛、排位赛，以及冲刺排位赛和冲刺赛（适用于冲刺周末）。 |
| 观赛 | 提供央视赛车专区、体育节目单、CCTV-5 和 CCTV-5+ 官方直播页等入口。转播场次、播出时间和播放条件以来源平台为准。 |

**本地缓存** · 新闻、积分榜、赛历和赛果会优先显示已有缓存，再尝试联网更新。离线时可查看此前已缓存的部分数据和文章，视频播放需要联网。

**界面设置** · 支持简体中文和英文，可设置默认语言、调整标签页顺序，并切换深色或浅色主题。

## 下载与安装

安装包适用于 **Windows 10 版本 2004（Build 19041）及以上的 x64 系统**，包括 Windows 11 x64。

1. 打开 [v0.1.0 发布页](https://github.com/David-Yao5483/Apex-F1/releases/tag/v0.1.0)，在 **Assets** 下载 `Apex-F1-v0.1.0-win-x64.msix` 和 `Apex-F1-Signing.cer`。
2. 安装包使用自签名证书。首次安装时，右键点击 `.cer` 并选择 **安装证书**，以管理员权限将它导入 **本地计算机 → 受信任的人（Trusted People）**。
3. 双击 `.msix` 完成安装，然后从开始菜单打开 **Apex F1**。

应用内网页阅读和视频播放需要 Microsoft Edge WebView2 Runtime。如果系统缺少此组件，可前往 [Microsoft 下载页面](https://developer.microsoft.com/microsoft-edge/webview2/) 安装。

## 第一次使用

启动后默认打开 **新闻**。如果你想确认比赛时间，切换到 **赛历**，点击对应分站即可查看各环节的本地时间。按 `Ctrl+F` 可定位搜索框，点击标题栏的齿轮可设置默认语言和标签页顺序。

## 从源码构建

项目使用 C#、.NET 10、WinUI 3 和 Windows App SDK。在 Windows 上安装 [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) 后，在仓库根目录运行：

```powershell
dotnet build .\ApexF1.csproj -p:Platform=x64
.\bin\x64\Debug\net10.0-windows10.0.26100.0\win-x64\ApexF1.exe
```