#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace cn.apptrace.unity
{
    internal static class ApptraceIosPrivacyPostprocess
    {
        private const string BundleName = "ApptracePrivacy.bundle";
        private const string ManifestName = "PrivacyInfo.xcprivacy";

        [PostProcessBuild(1000)]
        public static void AddPrivacyManifest(BuildTarget target, string exportPath)
        {
            if (target != BuildTarget.iOS)
                return;

            var source = Path.Combine(Application.dataPath, "Plugins", "iOS", "Editor", ManifestName);
            var bundlePath = Path.Combine(exportPath, BundleName);
            Directory.CreateDirectory(bundlePath);
            File.Copy(source, Path.Combine(bundlePath, ManifestName), true);

            var bundleInfo = new PlistDocument();
            bundleInfo.root.SetString("CFBundleIdentifier", "cn.apptrace.unity.privacy");
            bundleInfo.root.SetString("CFBundleName", "ApptracePrivacy");
            bundleInfo.root.SetString("CFBundlePackageType", "BNDL");
            bundleInfo.root.SetString("CFBundleVersion", "1");
            bundleInfo.WriteToFile(Path.Combine(bundlePath, "Info.plist"));

            var projectPath = PBXProject.GetPBXProjectPath(exportPath);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);
            var fileGuid = project.FindFileGuidByProjectPath(BundleName);
            if (string.IsNullOrEmpty(fileGuid))
                fileGuid = project.AddFolderReference(BundleName, BundleName);

            project.AddFileToBuild(project.GetUnityMainTargetGuid(), fileGuid);
            project.WriteToFile(projectPath);
        }
    }
}
#endif
