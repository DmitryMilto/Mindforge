#if UNITY_IOS
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEditor.iOS.Xcode.Extensions;
using Debug = Severex.Tools.DDebug;

public class PostBuildProcessor
{
    private static readonly string[] Locales = {"en","es","pt","fr","zh",}; // {"en", "ru", , , "de", , "it", "ja", "zh", "ko"};
    private static bool EnableBitcode = false;


    [PostProcessBuild(45)] //must be between 40 and 50 to ensure that it's not overriden by Podfile generation (40) and that it's added before "pod install" (50)
    private static void PostProcessBuild_iOS(BuildTarget target, string buildPath)
    {
        if (target == BuildTarget.iOS)
        {
            File.AppendAllText(Path.Combine(buildPath, "Podfile"), "\nuse_frameworks!");
        }

        Debug.Log($"[PostBuildProcessIOS]: PostBuildProcesses completed");
    }


    [PostProcessBuild(500)]
    private static void PostProcessBuild(BuildTarget target, string buildPath)
    {
        if (target == BuildTarget.iOS)
        {
            UpdateInfoPlist(buildPath);
            AddInfoPlistLocalizations(buildPath);
            UpdateProj(buildPath);
            SetRunScheme(buildPath);
            SetupBitcode(buildPath);
            AddFrameworks(buildPath);
        }
    }

    private static void UpdateInfoPlist(string path)
    {
        //OPEN INFO.PLIST FILE
        var plistPath = path + "/Info.plist";
        var pd = new PlistDocument();
        pd.ReadFromFile(plistPath);

        //ADD SUPPORTED LANGUAGES  
        var localesPlistArray = new PlistElementArray();
        foreach (var locale in Locales)
        {
            localesPlistArray.AddString(locale);
        }

        if (!pd.root.values.ContainsKey("CFBundleLocalizations"))
        {
            pd.root.values.Add("CFBundleLocalizations", localesPlistArray);
        }

        if (!pd.root.values.ContainsKey("NSCameraUsageDescription"))
            pd.root.values.Add("NSCameraUsageDescription",
                new PlistElementString("Application would like to use camera."));

        if (!pd.root.values.ContainsKey("NSUserTrackingUsageDescription"))
            pd.root.values.Add("NSUserTrackingUsageDescription",
                new PlistElementString(
                    "Help us to deliver better user experience, tailor more exciting content, and also avoid irrelevant ads by allowing access to tracking data"));

        if (!pd.root.values.ContainsKey("ITSAppUsesNonExemptEncryption"))
            pd.root.values.Add("ITSAppUsesNonExemptEncryption", new PlistElementBoolean(false));

        if (pd.root.values.ContainsKey("UIViewControllerBasedStatusBarAppearance"))
        {
            pd.root.values.Remove("UIViewControllerBasedStatusBarAppearance");
        }

        if (!pd.root.values.ContainsKey("FirebaseMessagingAutoInitEnabled"))
        {
            pd.root.values.Add("FirebaseMessagingAutoInitEnabled", new PlistElementBoolean(false));
        }
        else
        {
            pd.root.values["FirebaseMessagingAutoInitEnabled"] = new PlistElementBoolean(false);
        }

        if (!pd.root.values.ContainsKey("FIREBASE_ANALYTICS_COLLECTION_ENABLED"))
        {
            pd.root.values.Add("FIREBASE_ANALYTICS_COLLECTION_ENABLED", new PlistElementBoolean(false));
        }
        else
        {
            pd.root.values["FIREBASE_ANALYTICS_COLLECTION_ENABLED"] = new PlistElementBoolean(false);
        }

        if (!pd.root.values.ContainsKey("FacebookAutoInitEnabled"))
        {
            pd.root.values.Add("FacebookAutoInitEnabled", new PlistElementBoolean(false));
        }
        else
        {
            pd.root.values["FacebookAutoInitEnabled"] = new PlistElementBoolean(false);
        }

        pd.WriteToFile(plistPath);
    }

    private static void AddInfoPlistLocalizations(string path)
    {
        var resourcesFolder = Directory.GetCurrentDirectory() + "/IosResources/Localizations/";
        var dirs = Directory.GetDirectories(resourcesFolder, "*.lproj");
        if (dirs != null && dirs.Length != 0)
        {
            var projPath = path + "/Unity-iPhone.xcodeproj/project.pbxproj";
            var proj = new PBXProject();
            proj.ReadFromFile(projPath);
            var unityIphoneProject = proj.GetUnityMainTargetGuid();
            for (var i = 0; i < dirs.Length; i++)
            {
                var dirName = dirs[i].Substring(dirs[i].LastIndexOf("/") + 1);
                var outDir = Path.Combine(path, dirName);

                if (Directory.Exists(dirs[i]))
                {
                    if (!Directory.Exists(outDir))
                    {
                        Directory.CreateDirectory(outDir);
                    }

                    var fileInfos = new DirectoryInfo(dirs[i]).GetFiles();
                    if (fileInfos != null)
                    {
                        foreach (var fileInfo in fileInfos)
                        {
                            if (!fileInfo.Name.EndsWith(".meta"))
                            {
                                File.Copy(fileInfo.FullName, Path.Combine(outDir, fileInfo.Name), true);
                            }
                        }
                    }
                }

                var guid = proj.AddFolderReference(outDir, dirName);
                proj.AddFileToBuild(unityIphoneProject, guid);
            }

            proj.WriteToFile(projPath);

            // Changed development localization to English United Kingdom to show supported language English in build meta.
            // Fixed deprecated localizations.
            var projRaw = File.ReadAllText(projPath);
            projRaw = Regex.Replace(projRaw, "developmentRegion\\s*?=\\s*?English", $"developmentRegion = en-GB");
            projRaw = Regex.Replace(projRaw, "knownRegions\\s*?=\\s*?\\(\\n[\\s\\S\\n]*?\\);",
                $"knownRegions = (\n\t\t\t\t{string.Join(",\n", Locales)}\n\t\t\t);");
            File.WriteAllText(projPath, projRaw);
        }
    }

    private static void UpdateProj(string path)
    {
        var projPath = path + "/Unity-iPhone.xcodeproj/project.pbxproj";

        var proj = new PBXProject();
        proj.ReadFromFile(projPath);

        var targetMain = proj.GetUnityMainTargetGuid();
        proj.SetBuildProperty(targetMain, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "YES");
        proj.SetBuildProperty(targetMain, "OTHER_LDFLAGS", "-ObjC");
        proj.SetBuildProperty(proj.GetUnityFrameworkTargetGuid(), "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");

        proj.WriteToFile(projPath);
    }

    private static void SetRunScheme(string path)
    {
        var filePath = path + "/Unity-iPhone.xcodeproj/xcshareddata/xcschemes/Unity-iPhone.xcscheme";
        var text = File.ReadAllText(filePath);

        var xDoc = XDocument.Parse(text);
        var schemeElement = xDoc.Element("Scheme");
        if (schemeElement == null)
            throw new Exception("Error parsing schemes file");

        var launchElement = schemeElement.Element("LaunchAction");
        launchElement.Attribute("buildConfiguration").Value = "Debug";
        xDoc.Save(filePath);
    }

    private static void SetupBitcode(string pathToBuiltProject)
    {
        var project = new PBXProject();
        var pbxPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
        project.ReadFromFile(pbxPath);
        SetupBitcodeFramework(project);
        SetupBitcodeMain(project);
        project.WriteToFile(pbxPath);
    }

    private static void SetupBitcodeFramework(PBXProject project)
    {
        SetupBitcode(project, project.GetUnityFrameworkTargetGuid());
    }

    private static void SetupBitcodeMain(PBXProject project)
    {
        SetupBitcode(project, project.GetUnityMainTargetGuid());
    }

    private static void SetupBitcode(PBXProject project, string targetGUID)
    {
        project.SetBuildProperty(targetGUID, "ENABLE_BITCODE", EnableBitcode ? "YES" : "NO");
    }
    
    private static void AddFrameworks(string pathToBuiltProject)
    {
        var project = new PBXProject();
        var pbxPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
        project.ReadFromFile(pbxPath);
        var targetMain = project.GetUnityMainTargetGuid();
        project.AddFrameworkToProject(targetMain, "AdSupport.framework", false);

        // Add `-ObjC` to "Other Linker Flags".
        project.AddBuildProperty(targetMain, "OTHER_LDFLAGS", "-ObjC");

        project.WriteToFile(pbxPath);
    }
}
#endif