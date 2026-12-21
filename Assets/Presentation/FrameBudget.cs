using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public partial class QuickPlay {
    // Exclude setup, menus, cutaways and waiting for input. No sample allocations per frame.
    readonly int[] frameBuckets=new int[201];
    int samples,windowFrames;
    double sampleTime,windowTime;
    float startScale;
    UniversalRenderPipelineAsset pipeline;
    void MeasureFrames(){
        if(phase==Phase.Toss&&samples>0){
            System.Array.Clear(frameBuckets,0,frameBuckets.Length);
            samples=windowFrames=0;sampleTime=windowTime=0;
        }
        if(phase==Phase.End&&previous!=phase&&samples>0){
            int sum=0,p95=0;
            for(;p95<200;p95++){
                sum+=frameBuckets[p95];
                if(sum>=samples*.95)break;
            }
            Debug.Log($"ATC_PERF {Screen.width}x{Screen.height} frames={samples} fps={samples/sampleTime:F1} p95_ms={p95} scale={pipeline.renderScale:F2}");
        }
        if(phase!=Phase.Runup&&phase!=Phase.Ball&&phase!=Phase.Hit&&phase!=Phase.Return)return;
        if(previous==Phase.Ready)return;
        float dt=Time.unscaledDeltaTime;
        if(dt<=0)return;
        samples++;sampleTime+=dt;
        frameBuckets[Mathf.Min(200,Mathf.RoundToInt(dt*1000))]++;
        windowFrames++;windowTime+=dt;
        if(windowFrames<150)return;
        double fps=windowFrames/windowTime;
        float scale=pipeline.renderScale;
        if(fps<53)scale=Mathf.Max(.8f,scale-.1f);
        else if(fps>59)scale=Mathf.Min(startScale,scale+.05f);
        if(Mathf.Abs(scale-pipeline.renderScale)>.001f)pipeline.renderScale=scale;
        windowFrames=0;windowTime=0;
    }
}
