using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
[InitializeOnLoad]
public static class CreaseTools {
    static CreaseTools(){
        if(!Application.isBatchMode) EditorApplication.delayCall+=()=>{
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(System.IO.File.Exists("Assets/QuickPlay.unity")){ Pipeline();return; }
            Ground();
        };
    }
    static void Pipeline(){
            if(UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline==null){
                var renderer=ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer,"Assets/GroundRenderer.asset");
                var pipeline=ScriptableObject.CreateInstance<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>();
                var data=new SerializedObject(pipeline);
                var renderers=data.FindProperty("m_RendererDataList");
                renderers.arraySize=1;
                renderers.GetArrayElementAtIndex(0).objectReferenceValue=renderer;
                data.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(pipeline,"Assets/GroundPipeline.asset");
                UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline=pipeline;
                AssetDatabase.SaveAssets();
            }
            var active=UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
            if(!active || active.scriptableRenderer==null)throw new System.Exception("Ground requires a URP renderer");
            QualitySettings.renderPipeline=active;
            var renderersProp=new SerializedObject(active).FindProperty("m_RendererDataList");
            var forward=(UnityEngine.Rendering.Universal.UniversalRendererData)renderersProp.GetArrayElementAtIndex(0).objectReferenceValue;
            if(!forward.postProcessData){
                forward.postProcessData=AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.PostProcessData>(
                    "Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
                if(!forward.postProcessData)throw new System.Exception("Missing URP post-processing resources");
                EditorUtility.SetDirty(forward);
            }
            BroadcastAssets.Configure(active);
            EditorUtility.SetDirty(active);
            foreach(string mode in new[]{"Lit","Unlit"}){
                var shader=Shader.Find("Universal Render Pipeline/"+mode);
                if(!shader)throw new System.Exception("Missing URP "+mode);
                string path="Assets/Resources/Crease"+mode+".mat";
                var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!mat){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
                mat.shader=shader;
                if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",.12f);
                EditorUtility.SetDirty(mat);
                Debug.Log($"ATC_BUILD {active.name} {active.scriptableRenderer.GetType().Name} {path} {shader.name}");
            }
            AssetDatabase.SaveAssets();
    }
    [MenuItem("Crease/Check rules")]
    public static void Check(){
        MatchChecks.Run();
        foreach(var eventName in new[]{"Toss","Four","Six","Wicket","Result"})
            if(Resources.LoadAll<AudioClip>("Calls/"+eventName).Length<2)
                throw new System.Exception("Missing calls: "+eventName);
        foreach(var name in new[]{"Hawks","Foxes"})
            if(!Resources.Load<AudioClip>("Chants/"+name))throw new System.Exception("Missing chant: "+name);
         Debug.Log("Match checks passed");
    }
    [MenuItem("Crease/Create ground")]
    public static void Ground(){
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        Pipeline();
        if(System.IO.File.Exists("Assets/QuickPlay.unity")){
            EditorSceneManager.OpenScene("Assets/QuickPlay.unity");
            return;
        }
        string path=AssetDatabase.GenerateUniqueAssetPath("Assets/QuickPlay.unity");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects,NewSceneMode.Single);
        new GameObject("Quick Play").AddComponent<QuickPlay>();
        EditorSceneManager.SaveScene(scene,path);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
    }
    public static void CI(){
        try {
            if(Application.unityVersion!="6000.0.38f1" || EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)
                throw new System.Exception("Expected 6000.0.38f1 targeting WebGL");
            Ground();
            Web();
            System.IO.File.WriteAllText("Builds/UnityWeb/unity-version.txt",Application.unityVersion);
            EditorApplication.Exit(0);
        }catch(System.Exception error){
            Debug.LogException(error);
            EditorApplication.Exit(1);
        }
    }
    [MenuItem("Crease/Build Web")]
    public static void Web(){
        Pipeline();
        var grade=Object.FindAnyObjectByType<UnityEngine.Rendering.Volume>();
        if(!grade)grade=new GameObject("Afternoon grade").AddComponent<UnityEngine.Rendering.Volume>();
        grade.isGlobal=true;grade.sharedProfile=Resources.Load<UnityEngine.Rendering.VolumeProfile>("Afternoon");
        PlayerSettings.productName="At the Crease";
        Check();
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(!Object.FindAnyObjectByType<QuickPlay>() || scene.path=="" || !EditorSceneManager.SaveScene(scene))
            throw new System.Exception("Open a saved Quick Play scene");
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=false;
        System.IO.Directory.CreateDirectory("Builds/UnityWeb");
        var report=BuildPipeline.BuildPlayer(new[]{scene.path},"Builds/UnityWeb",BuildTarget.WebGL,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Web build failed");
    }
}
