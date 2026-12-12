# Apptrace Unity3D SDK

Apptrace 是一个移动应用推广追踪平台，支持免填写邀请码、安装渠道归因和推广效果统计，也可通过推广链接唤醒 App 并传递业务参数。[访问 Apptrace 官网](https://www.apptrace.cn/)

## 导入插件

下载仓库中的 ApptraceUnityPlugin.unitypackage，打开 Unity 或团结工程，在 Assets → Import Package → Custom Package 中导入。升级时，先从宿主工程移除旧版 Apptrace Android JAR 和旧版 libApptraceSDK.a，避免重复链接。

- Unity 插件版本为 1.2.3，Android 和 iOS 原生 SDK 均为 1.2.2。
- Android 最低 API 23，在宿主 Manifest 中设置 AppKey 和 Scheme。
- iOS 使用静态 XCFramework，SDK 从宿主 Info.plist 的 cn.apptrace.appKey 读取 AppKey。导出 Xcode 工程时会把 ApptracePrivacy.bundle 加入应用目标，包内包含声明 Apptrace 所用 UserDefaults API 的 PrivacyInfo.xcprivacy。

## 运行示例

使用团结引擎打开 example 目录，打开 Assets/ApptraceExample.unity。示例已包含插件。编辑器可预览页面，安装参数和链接唤醒请在移动设备验证。[Android 和 iOS 测试步骤](example/README.md)

更多接入说明见 [Unity 接入文档](https://www.apptrace.cn/docs/integration/unity3d)。
