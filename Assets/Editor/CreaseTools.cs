using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
[InitializeOnLoad]
public static class CreaseTools {
    static CreaseTools(){
        EditorApplication.delayCall+=()=>{
            if(EditorApplication.isPlayingOrWillChangePlaymode || System.IO.File.Exists("Assets/QuickPlay.unity"))return;
            if(UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline==null){
                var renderer=ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer,"Assets/GroundRenderer.asset");
                var pipeline=UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline,"Assets/GroundPipeline.asset");
                UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline=pipeline;
                AssetDatabase.SaveAssets();
            }
            Ground();
        };
    }
    [MenuItem("Crease/Check rules")]
    public static void Check(){
        MatchChecks.Run(); Debug.Log("Match checks passed");
    }
    [MenuItem("Crease/Create ground")]
    public static void Ground(){
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        string path=AssetDatabase.GenerateUniqueAssetPath("Assets/QuickPlay.unity");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
        new GameObject("Quick Play").AddComponent<QuickPlay>();
        EditorSceneManager.SaveScene(scene,path);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
    }
    [MenuItem("Crease/Build Web")]
    public static void Web(){
        Check();
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(!Object.FindAnyObjectByType<QuickPlay>() || scene.path=="" || !EditorSceneManager.SaveScene(scene))
            throw new System.Exception("Open a saved Quick Play scene");
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        var report=BuildPipeline.BuildPlayer(new[]{scene.path},"Builds/Web",BuildTarget.WebGL,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Web build failed");
    }
}
