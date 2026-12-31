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
        public static void BuildMac()=>Build(BuildTarget.StandaloneOSX,"Prism Grove.app");
        public static void BuildIOS()=>Build(BuildTarget.iOS,"iOS");
        static void Build(BuildTarget target,string name)
        {
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Builds"));
            Directory.CreateDirectory(dir);
            var report=BuildPipeline.BuildPlayer(new[]{Scene},Path.Combine(dir,name),target,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception(report.summary.result.ToString());
            foreach(var file in report.packedAssets)
                foreach(var asset in file.contents){
                    string path=asset.sourceAssetPath;
                    if(path.Contains("Reference/")||path.EndsWith("paths.tsv")||path.Contains("工作包")||path.Contains("/Editor/Verify"))
                        throw new Exception("Unwanted test asset "+path);
                }
            Debug.Log("GARDEN_BUILD_OK "+target+" "+report.summary.totalSize);
        }
    }
}
