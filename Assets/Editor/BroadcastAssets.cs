using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Build resources ahead of WebGL shader stripping, including on a clean CI checkout.
internal static class BroadcastAssets {
    const string Root="Assets/Resources/";
    public static void Configure(UniversalRenderPipelineAsset pipeline) {
        pipeline.supportsHDR=true;
        pipeline.msaaSampleCount=2;
        pipeline.shadowDistance=52;
        pipeline.shadowCascadeCount=2;
        var so=new SerializedObject(pipeline);
        so.FindProperty("m_MainLightShadowsSupported").boolValue=true;
        so.FindProperty("m_SoftShadowsSupported").boolValue=true;
        so.FindProperty("m_MainLightShadowmapResolution").intValue=1024;
        so.ApplyModifiedPropertiesWithoutUndo();
        const string post=Root+"Afternoon.asset";
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(post);
        if(!profile){
            profile=ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile,post);
            var bloom=profile.Add<Bloom>();
            bloom.intensity.Override(.14f);
            bloom.threshold.Override(1.12f);
            bloom.scatter.Override(.52f);
            bloom.highQualityFiltering.Override(false);
            AssetDatabase.AddObjectToAsset(bloom,profile);
            var tone=profile.Add<Tonemapping>();
            tone.mode.Override(TonemappingMode.ACES);
            AssetDatabase.AddObjectToAsset(tone,profile);
            EditorUtility.SetDirty(profile);
        }
        BakeSurface("Outfield",false);
        BakeSurface("Clay",true);
        Controller();
    }
    static void BakeSurface(string name,bool clay){
        string path=Root+name+".asset";
        if(AssetDatabase.LoadAssetAtPath<Texture2D>(path))return;
        int w=clay?256:512,h=clay?1024:512;
        var tex=new Texture2D(w,h,TextureFormat.RGB24,true,false){
            name=name,wrapMode=clay?TextureWrapMode.Clamp:TextureWrapMode.Repeat,anisoLevel=4
        };
        var pixels=new Color32[w*h];
        var random=new System.Random(844);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            float u=x/(float)w,v=y/(float)h;
            float grain=(float)random.NextDouble()-.5f;
            float patch=Mathf.PerlinNoise(u*13,v*(clay?68:4))-.5f;
            float streak=Mathf.PerlinNoise(u*80,v*24)-.5f;
            Color tint;
            if(clay){
                float dx=(u-.5f)*3.08f,z=v*23.7f-2.34f;
                float marks=0;
                foreach(float mark in wear){
                    float dz=z-mark;
                    marks+=Mathf.Exp(-4*dx*dx-1.6f*dz*dz);
                }
                float scrape=Mathf.Clamp01(marks*(.6f+patch+streak)+Mathf.Abs(dx)*.055f);
                tint=Color.Lerp(new Color(.69f,.52f,.32f),new Color(.37f,.245f,.16f),scrape);
                tint*=1+grain*.18f+patch*.17f+streak*.075f;
            }else{
                float stripe=y<h/2?1:.865f;
                tint=new Color(.226f,.491f,.201f)*(stripe+grain*.25f+patch*.16f+streak*.07f);
            }
            pixels[y*w+x]=tint;
        }
        tex.SetPixels32(pixels);tex.Apply(true,false);
        // RGB24 works on WebGL2 without a desktop-specific compression extension.
        AssetDatabase.CreateAsset(tex,path);
    }
    static readonly float[] wear={.15f,.72f,4.8f,5.7f,13.4f,14.6f,18.6f,19.1f};
    static void Controller(){
        string path=Root+"Cricket.controller";
        if(AssetDatabase.LoadAssetAtPath<AnimatorController>(path))return;
        var ac=AnimatorController.CreateAnimatorControllerAtPath(path);
        var machine=ac.layers[0].stateMachine;
        foreach(var motion in CricketMotion.Clips){
            var clip=new AnimationClip{name=motion.name,frameRate=30};
            void Curve(string property,float peak,float finish){
                var curve=new AnimationCurve(new Keyframe(0,0),new Keyframe(motion.seconds*.52f,peak),new Keyframe(motion.seconds,finish));
                AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("",typeof(CricketMotion),property),curve);
            }
            Curve("lean",motion.lean,motion.loop?0:motion.lean*.28f);
            Curve("twist",motion.twist,motion.loop?0:motion.twist*.7f);
            Curve("lift",motion.lift,motion.loop?0:motion.lift*.65f);
            var options=AnimationUtility.GetAnimationClipSettings(clip);
            options.loopTime=motion.loop;
            AnimationUtility.SetAnimationClipSettings(clip,options);
            AssetDatabase.AddObjectToAsset(clip,ac);
            var state=machine.AddState(motion.name);state.motion=clip;
            if(motion.name=="Idle Stance")machine.defaultState=state;
        }
        EditorUtility.SetDirty(ac);
    }
}
