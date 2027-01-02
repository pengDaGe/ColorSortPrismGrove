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
        public static void CheckCarry(){
            var scene=EditorSceneManager.OpenScene(Scene);
            scene.GetRootGameObjects()[0].GetComponent<GrovePlay>().CheckCarry();
        }
        [MenuItem("Garden/Verify undo")]
        public static void CheckUndo(){
            var scene=EditorSceneManager.OpenScene(Scene);
            scene.GetRootGameObjects()[0].GetComponent<GrovePlay>().CheckUndo(SessionChecks.Solutions());
        }
        [MenuItem("Garden/Verify garden growth")]
        public static void CheckGrowth(){
            var scene=EditorSceneManager.OpenScene(Scene);
            scene.GetRootGameObjects()[0].GetComponent<GrovePlay>().CheckGrowth();
        }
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
            var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            foreach(string name in new[]{"Level1","Garden"}){
                if(name=="Garden")view.PreviewHome();
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(dir,name+".png"),tex.EncodeToPNG());
            }
            RenderTexture.active=null;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
            UnityEngine.Object.DestroyImmediate(tex);
        }
        public static void BuildMac()=>Build(BuildTarget.StandaloneOSX,"Prism Grove.app");
        public static void BuildIOS()=>Build(BuildTarget.iOS,"iOS-Garden");
        public static void BuildPhoneQA()=>Build(BuildTarget.iOS,"PhoneQA",true);
        public static void Preview()=>Build(BuildTarget.StandaloneOSX,"Prism Grove Garden.app");
        static void Build(BuildTarget target,string name,bool qa=false)
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Garden/Resources/Glass/Brand.png");
            if(importer.textureCompression!=TextureImporterCompression.Uncompressed) {
                importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
            }
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,
                new[]{Resources.Load<Texture2D>("Glass/Brand")},IconKind.Application);
            PlayerSettings.bundleVersion="1.1.0";
            PlayerSettings.iOS.buildNumber="2";
            AssetDatabase.SaveAssets();
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Builds"));
            Directory.CreateDirectory(dir);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{Scene},locationPathName=Path.Combine(dir,name),target=target,
                options=BuildOptions.DetailedBuildReport,extraScriptingDefines=qa?new[]{"GROVE_QA"}:Array.Empty<string>()
            });
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception(report.summary.result.ToString());
            int campaigns=0;
            foreach(var file in report.packedAssets)
                foreach(var asset in file.contents){
                    string path=asset.sourceAssetPath;
                    if(path.EndsWith("Garden/Resources/Campaign.json"))campaigns++;
                    if(path.Contains("Reference/")||path.EndsWith("paths.tsv")||path.Contains("工作包")||path.Contains("/Editor/Verify"))
                        throw new Exception("Unwanted test asset "+path);
                }
            // Incremental exports can reuse all data and return an empty packedAssets array.
            var dataRoot=Path.Combine(dir,name,target==BuildTarget.iOS?"Data":"Contents/Resources/Data");
            var resource=System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(dataRoot,"resources.assets")));
            string campaign=Resources.Load<TextAsset>("Campaign").text;
            if(!resource.Contains(campaign)||campaign.Contains("\"path\"")||campaign.Contains("\"solution\""))
                throw new Exception("Embedded campaign does not match release data");
            foreach(string asset in Directory.GetFiles(dataRoot,"*.assets")){
                var body=System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(asset));
                if(body.Contains("paths.tsv")||body.Contains("工作包.json")||body.Contains("\"path\":[[")||body.Contains("Reference/rules.cjs"))
                    throw new Exception("Unexpected fixture in "+asset);
            }
            Debug.Log("GROVE_RESOURCE_MATCH "+campaign.Length);
            Debug.Log("GARDEN_BUILD_OK "+target+" "+report.summary.totalSize+" campaign="+campaigns);
        }
    }
}
