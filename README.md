# 小61计时器 (Cat61Timer) 🐱⏰

一个可爱的 Windows 桌面倒计时软件：设好时间，等小61（黑棕虎斑猫）开饭！

基于 C# + WPF（.NET Framework 4.7.2，VS2017）开发，架构参考了开源项目 [Easy-Cat-Timer](https://github.com/xujiangjiang/Easy-Cat-Timer)。

## ✨ 功能

- 🐾 **猫咪状态联动**：设时=闲趴 / 倒计时=奔向罐罐 / 暂停=打盹 / 完成=开饭（摸摸它还有小表情）
- ⏱️ **倒计时**：时（0-9）+ 分设置，暂停 / 继续 / 重置；截止时间戳换算，UI 卡顿也不掉秒
- 🎉 **时间到弹窗**：屏幕上方居中滑入横幅 + 橙色闪动提示 + 自动关闭
- 📊 **任务栏进度条**：进行中绿色 / 暂停黄色 / 完成红色，标题实时显示剩余时间
- 📌 **可爱窗口**：无边框圆角卡片，可拖动、最小化，记住上次设置和窗口位置
- 🔔 回车开始、箭头按住连调、鼠标滚轮调数

## 🚀 使用

直接运行 `Cat61Timer/bin/Release/Cat61Timer.exe`，或用 Visual Studio 2017+ 打开 `Cat61Timer.sln` 自行编译。

## 📁 项目结构

```
CatTimer/
├─ Cat61Timer.sln
└─ Cat61Timer/
   ├─ AppManager.cs          # 入口管理类
   ├─ MainWindow.xaml        # 主窗口（设时/倒计时/完成三态）
   ├─ NotificationWindow.xaml# 时间到的通知弹窗
   ├─ Assets/                # 猫咪图片 + 图标
   ├─ Code/
   │  ├─ Data/               # 数据类（双向绑定）
   │  ├─ Struct/DayTime.cs   # 时间结构
   │  ├─ System/             # TimeSystem/CatSystem/SaveSystem/NotificationSystem
   │  └─ Other/              # 枚举、工具、转换器
   └─ Xaml styles in App.xaml
```

## 📜 许可

仅供学习交流使用～
