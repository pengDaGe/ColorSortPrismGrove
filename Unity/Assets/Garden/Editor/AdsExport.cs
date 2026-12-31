#if UNITY_IOS
using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
namespace Garden
{
    public static class AdsExport
    {
        [PostProcessBuild(120)]
        public static void Install(BuildTarget target,string path)
        {
            if(target!=BuildTarget.iOS)return;
            var project=new PBXProject();
            string pbx=PBXProject.GetPBXProjectPath(path);
            project.ReadFromFile(pbx);
            string fw=project.GetUnityFrameworkTargetGuid(),main=project.GetUnityMainTargetGuid();
            string cache=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Builds/AdSDK"));
            foreach(string name in new[]{"GoogleMobileAds","UserMessagingPlatform"}){
                string rel="Frameworks/"+name+".xcframework";
                string source=Path.Combine(cache,name+".xcframework");
                if(!Directory.Exists(source))throw new FileNotFoundException("Run bash Tools/prepare-ads.sh first",source);
                FileUtil.ReplaceDirectory(source,Path.Combine(path,rel));
                var id=project.FindFileGuidByProjectPath(rel);
                if(String.IsNullOrEmpty(id))id=project.AddFile(rel,rel,PBXSourceTree.Source);
                project.AddFileToBuild(fw,id);
                string bundle=name+"Privacy.bundle";
                Directory.CreateDirectory(Path.Combine(path,bundle));
                File.Copy(Path.Combine(source,"ios-arm64",name+".framework","PrivacyInfo.xcprivacy"),
                    Path.Combine(path,bundle,"PrivacyInfo.xcprivacy"),true);
                var privacy=project.FindFileGuidByProjectPath(bundle);
                if(String.IsNullOrEmpty(privacy))privacy=project.AddFile(bundle,bundle,PBXSourceTree.Source);
                project.AddFileToBuild(main,privacy);
            }
            foreach(string lib in new[]{"AdSupport","AudioToolbox","AVFoundation","CFNetwork","CoreGraphics","CoreMedia","CoreTelephony","CoreVideo","Foundation","JavaScriptCore","MediaPlayer","MessageUI","MobileCoreServices","Network","QuartzCore","SafariServices","Security","StoreKit","SystemConfiguration","UIKit","WebKit","MarketplaceKit"})
                project.AddFrameworkToProject(fw,lib+".framework",lib=="MarketplaceKit");
            project.AddBuildProperty(fw,"OTHER_LDFLAGS","-ObjC");
            project.AddBuildProperty(fw,"OTHER_LDFLAGS","-lsqlite3");
            project.AddBuildProperty(fw,"OTHER_LDFLAGS","-lz");
            project.AddBuildProperty(fw,"LIBRARY_SEARCH_PATHS","$(TOOLCHAIN_DIR)/usr/lib/swift/$(PLATFORM_NAME)");
            project.AddBuildProperty(fw,"LIBRARY_SEARCH_PATHS","$(SDKROOT)/usr/lib/swift");
            project.WriteToFile(pbx);
            var info=new PlistDocument();string plist=Path.Combine(path,"Info.plist");info.ReadFromFile(plist);
            if(Path.GetFileName(path)=="PhoneQA"){
                project.SetBuildProperty(main,"PRODUCT_BUNDLE_IDENTIFIER","com.pengdage.prismgrove.qa");
                project.WriteToFile(pbx);
                info.root.SetString("CFBundleDisplayName","Grove QA");
            }
            info.root.SetString("GADApplicationIdentifier","ca-app-pub-3940256099942544~1458002511");
            info.root.SetBoolean("GADDelayAppMeasurementInit",true);
            info.WriteToFile(plist);
        }
    }
}
#endif
