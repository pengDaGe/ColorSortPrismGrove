using System;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;

namespace Garden
{
    public static class BuildGarden
    {
        public const string Scene="Assets/Garden/Play.unity";
        static void MakeScene()
        {
            if(File.Exists(Scene))return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var obj=new GameObject("Morning Glasshouse",typeof(Camera),typeof(GrovePlay));
            obj.tag="MainCamera";
            var camera=obj.GetComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color32(15,69,63,255);
            camera.orthographic=true;camera.allowHDR=false;
            if(!EditorSceneManager.SaveScene(scene,Scene))throw new Exception("Failed to create scene");
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            PlayerSettings.iOS.targetDevice=iOSTargetDevice.iPhoneOnly;
            PlayerSettings.defaultScreenWidth=430;PlayerSettings.defaultScreenHeight=860;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.companyName="Prism Grove Studio";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS,"com.pengdage.prismgrove");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"com.pengdage.prismgrove.preview");
            AssetDatabase.SaveAssets();
        }
        [MenuItem("Garden/Check playable scene")]
        public static void Check(){
            MakeScene();
            SessionChecks.Run();
            var scene=EditorSceneManager.OpenScene(Scene);
            var view=scene.GetRootGameObjects()[0].GetComponent<GrovePlay>();
            if(!view)throw new Exception("Missing Play");
            view.CheckInput(SessionChecks.Solutions());
            Debug.Log("GARDEN_UI_OK");
        }
        public static void Full(){
            Verify.Run();
            Check();
            if(PlayerSettings.defaultInterfaceOrientation!=UIOrientation.Portrait ||
               PlayerSettings.iOS.targetDevice!=iOSTargetDevice.iPhoneOnly)throw new Exception("Check iPhone orientation");
            var campaign=Resources.Load<TextAsset>("Campaign").text;
            if(campaign.Contains("\"path\"") || campaign.Contains("\"solution\""))throw new Exception("Solution leak");
            Debug.Log("GARDEN_RELEASE_DATA_OK");
        }
        public static void Render(){
            var scene=EditorSceneManager.OpenScene(Scene);
            var obj=scene.GetRootGameObjects()[0];
            var cam=obj.GetComponent<Camera>();
            var view=obj.GetComponent<GrovePlay>();
            var dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Builds"));
            Directory.CreateDirectory(dir);
            var rt=RenderTexture.GetTemporary(780,1688,24);
            cam.targetTexture=rt;
            var file=Path.Combine(Application.temporaryCachePath,"render-"+Guid.NewGuid().ToString("N")+".json");
            view.Setup(file,new Rect(0,0,780,1688),780,1688);
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active=rt;
            var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(dir,"Level1.png"),tex.EncodeToPNG());
            RenderTexture.active=null;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
            UnityEngine.Object.DestroyImmediate(tex);
        }
        public static void BuildMac()=>Build(BuildTarget.StandaloneOSX,"Prism Grove.app");
        public static void BuildIOS()=>Build(BuildTarget.iOS,"iOS");
        static void Build(BuildTarget target,string name)
        {
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,
                new[]{Resources.Load<Texture2D>("Glass/Brand")},IconKind.Application);
            PlayerSettings.bundleVersion="1.0.0";
            PlayerSettings.iOS.buildNumber="1";
            AssetDatabase.SaveAssets();
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Builds"));
            Directory.CreateDirectory(dir);
            var report=BuildPipeline.BuildPlayer(new[]{Scene},Path.Combine(dir,name),target,BuildOptions.DetailedBuildReport);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception(report.summary.result.ToString());
            int campaigns=0;
            foreach(var file in report.packedAssets)
                foreach(var asset in file.contents){
                    string path=asset.sourceAssetPath;
                    if(path.EndsWith("Garden/Resources/Campaign.json"))campaigns++;
                    if(path.Contains("Reference/")||path.EndsWith("paths.tsv")||path.Contains("工作包")||path.Contains("/Editor/Verify"))
                        throw new Exception("Unwanted test asset "+path);
                }
            if(campaigns==0)throw new Exception("Campaign missing from build report");
            Debug.Log("GARDEN_BUILD_OK "+target+" "+report.summary.totalSize+" campaign="+campaigns);
        }
    }
}
