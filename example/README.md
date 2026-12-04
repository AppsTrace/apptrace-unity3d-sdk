# Apptrace Unity 示例

使用团结引擎 2022.3.62t19 打开此 example 目录。工程已经包含发布包中的插件文件。打开 Assets/ApptraceExample.unity，在编辑器点击 Play 可以查看界面。安装归因和唤醒回调需要在 Android 或 iOS 设备上测试。

## Android

1. 在 Player Settings 中将包名改为 Apptrace 平台登记的 Android 应用包名。默认示例包名为 cn.apptrace.unity.example。
2. 在 Assets/Plugins/Android/AndroidManifest.xml 中，将 YOUR_APPTRACE_APP_KEY 和 YOUR_APPTRACE_SCHEME 换成平台分配给测试应用的 AppKey 和 Scheme。最低系统为 Android API 23。
3. 在 Build Settings 中选择 Android 和 ApptraceExample 场景，点击 Build And Run。打开应用后点击 Get install parameters 查看返回值，再用 Apptrace 测试链接验证唤醒回调。

## iOS

1. 在 Player Settings 中设置 Apptrace 平台登记的 Bundle Identifier。选择 iOS 和 ApptraceExample 场景，导出 Xcode 工程。
2. 在导出的应用 Info.plist 中新增字符串键 cn.apptrace.appKey，值填入 Apptrace 分配给 iOS 应用的 AppKey。配置本机签名。测试 Universal Link 时，在 Signing & Capabilities 配置 Associated Domains。
3. 构建后可在应用包内检查 ApptracePrivacy.bundle/PrivacyInfo.xcprivacy。导出脚本会添加该资源包，宿主应用可继续维护自己的隐私清单。
4. 从 Xcode 安装到设备。打开应用后点击 Get install parameters，使用 Apptrace 测试链接验证唤醒。

真实 AppKey、Scheme、签名和设备构建产物仅用于本机测试。提交示例改动前请恢复占位值。
