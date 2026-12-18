using UnityEngine;
using static UnityEngine.Mathf;
public static class PlaceholderSound {
    static AudioClip Make(float seconds,float freq,float noise,int pulses=1,bool loop=false){
        int n=(int)(22050*seconds);
        var a=new float[n];
        var rand=new System.Random(321);
        float low=0;
        for(int i=0;i<n;i++){
            float t=i/22050f,u=i*pulses/(float)n;
            low=.84f*low+.16f*((float)rand.NextDouble()*2-1);
            float env=loop?.35f:seconds<.5f?Exp(-6*u):Sin(PI*(u-Floor(u)));
            float tone=Sin(2*PI*freq*t)*(1-noise);
            a[i]=Clamp(env*(noise*low*2+tone)*.72f,-1,1);
        }
        var c=AudioClip.Create("Placeholder",n,1,22050,false);
        c.SetData(a,0);return c;
    }
    public static void Fill(QuickPlay q){
        if(!q.crowd)q.crowd=Make(3,0,1,1,true);
        if(!q.crack)q.crack=Make(.18f,420,.64f);
        if(!q.bounce)q.bounce=Make(.12f,120,.52f);
        if(!q.timber)q.timber=Make(.33f,700,.6f);
        if(!q.toss)q.toss=Make(.28f,1440,.08f);
        if(!q.four)q.four=Make(1.4f,310,.97f);
        if(!q.six)q.six=Make(2.4f,480,.95f);
        if(!q.wicket)q.wicket=Make(1.2f,170,.86f,2);
        if(!q.sting)q.sting=Make(.8f,523,.01f,3);
        if(!q.chant)q.chant=Make(2,220,.7f,4);
        if(!q.victory)q.victory=Make(3,330,.75f,6);
        if(q.tossCalls==null||q.tossCalls.Length==0)q.tossCalls=Resources.LoadAll<AudioClip>("Calls/Toss");
        if(q.fourCalls==null||q.fourCalls.Length==0)q.fourCalls=Resources.LoadAll<AudioClip>("Calls/Four");
        if(q.sixCalls==null||q.sixCalls.Length==0)q.sixCalls=Resources.LoadAll<AudioClip>("Calls/Six");
        if(q.wicketCalls==null||q.wicketCalls.Length==0)q.wicketCalls=Resources.LoadAll<AudioClip>("Calls/Wicket");
        if(q.resultCalls==null||q.resultCalls.Length==0)q.resultCalls=Resources.LoadAll<AudioClip>("Calls/Result");
    }
}
