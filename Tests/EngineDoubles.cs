using System;
using static System.MathF;
// Minimal doubles for deterministic component logic checks. No rendering or mixing.
namespace UnityEngine {
 public class MonoBehaviour { public GameObject gameObject=new(); public void Destroy(object o){} }
 public class GameObject {
   public Transform transform=new(); public void SetActive(bool b){}
   public static GameObject CreatePrimitive(PrimitiveType t)=>new();
   public T AddComponent<T>() where T:new()=>new();
   public T GetComponent<T>() where T:new()=>new();
 }
 public enum PrimitiveType {Cube,Sphere,Cylinder,Capsule}
 public class Transform {
    public Vector3 position,localScale; public Quaternion rotation;
    public GameObject gameObject=>new();
    public T GetComponent<T>() where T:new()=>new();
    public void Rotate(float a,float b,float c){} public void SetParent(Transform t){}
    public void LookAt(Vector3 a){} public void LookAt(Vector3 a,Vector3 b){}
 }
 public class Collider{}
 public class Renderer{public Material material=new();}
 public class Material{public Color color;}
 public struct Vector3 {
    public float x,y,z;
    public Vector3(float i,float j,float k){x=i;y=j;z=k;}
    public float magnitude=>Sqrt(x*x+y*y+z*z);
    public static Vector3 up=new(0,1,0),forward=new(0,0,1),right=new(1,0,0),one=new(1,1,1),zero=new();
    public static Vector3 operator +(Vector3 a,Vector3 b)=>new(a.x+b.x,a.y+b.y,a.z+b.z);
    public static Vector3 operator *(Vector3 a,float b)=>new(a.x*b,a.y*b,a.z*b);
    public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>a*(1-t)+b*t;
    public static float Distance(Vector3 a,Vector3 b)=>(a+b*(-1)).magnitude;
    public static Vector3 MoveTowards(Vector3 a,Vector3 b,float d)=>Distance(a,b)<=d?b:Lerp(a,b,d/Distance(a,b));
    public static float Angle(Vector3 a,Vector3 b)=>Acos(Math.Clamp((a.x*b.x+a.y*b.y+a.z*b.z)/a.magnitude/b.magnitude,-1,1))*180/PI;
 }
 public struct Quaternion {
    float yaw; public static Quaternion identity=new();
    public static Quaternion Euler(float a,float b,float c)=>new(){yaw=b*PI/180};
    public static Vector3 operator *(Quaternion q,Vector3 v)=>new(v.z*Sin(q.yaw)+v.x*Cos(q.yaw),v.y,v.z*Cos(q.yaw)-v.x*Sin(q.yaw));
 }
 public static class Mathf {
    public const float PI=MathF.PI,Deg2Rad=PI/180,Rad2Deg=180/PI;
    public static float Sin(float x)=>MathF.Sin(x);public static float Cos(float x)=>MathF.Cos(x);
    public static float Sqrt(float x)=>MathF.Sqrt(x);public static float Exp(float x)=>MathF.Exp(x);
    public static float Abs(float x)=>MathF.Abs(x);public static float Floor(float x)=>MathF.Floor(x);
    public static float Pow(float a,float b)=>MathF.Pow(a,b);
    public static int FloorToInt(float x)=>(int)Floor(x);
    public static float Min(float a,float b)=>MathF.Min(a,b);public static int Min(int a,int b)=>Math.Min(a,b);
    public static int Max(int a,int b)=>Math.Max(a,b);public static int RoundToInt(float x)=>(int)MathF.Round(x);public static float Max(float a,float b)=>MathF.Max(a,b);
    public static float Clamp(float x,float a,float b)=>Math.Clamp(x,a,b);
    public static float Clamp01(float x)=>Clamp(x,0,1);
    public static float PingPong(float x,float n)=>n-Abs(x%(2*n)-n);
    public static float Lerp(float a,float b,float t)=>a+(b-a)*Clamp01(t);
    public static float InverseLerp(float a,float b,float x)=>Clamp01((x-a)/(b-a));
    public static float Round(float x)=>MathF.Round(x);
 }
 public static class Random {
    static System.Random rng=new(276);
    public static float value=>(float)rng.NextDouble();
    public static int Range(int a,int b)=>rng.Next(a,b);
    public static float Range(float a,float b)=>a+(b-a)*value;
 }
 public class AudioClip {
    public static implicit operator bool(AudioClip c)=>c!=null;
    public static AudioClip Create(string n,int a,int b,int c,bool d)=>new();
    public void SetData(float[] data,int offset){}
 }
 public class AudioSource {
    public bool isPlaying,loop;public float volume;public AudioClip clip;
    public System.Collections.Generic.List<AudioClip> calls=new();
    public void Play(){isPlaying=true;calls.Add(clip);}
    public void Stop(){isPlaying=false;calls.Clear();}
    public void PlayOneShot(AudioClip a,float v){calls.Add(a);}
 }
 public static class AudioListener {public static bool pause;}
 public static class Resources{
    public static T Load<T>(string path) where T:new()=>new();
    public static T[] LoadAll<T>(string path) where T:new()=>new T[]{new(),new()};
 }
 public class Camera{public static Camera main=new();public float fieldOfView;public Transform transform=new();}
 public static class Time{public static float deltaTime=1f/60;}
 public enum KeyCode{LeftArrow,RightArrow,A,Tab,LeftShift,RightShift,UpArrow,DownArrow,L,F,D,Space}
 public static class Input{
    public static bool simulateMouseWithTouches;
    public static bool GetKey(KeyCode k)=>false;
    public static bool GetKeyDown(KeyCode k)=>false;
 }
 public struct Color{public Color(float a,float b,float c,float d=1){}public static Color white,yellow,gray;}
 public class Rect{public float x,xMax,y,width,height;public Rect(float a,float b,float c,float d){x=a;xMax=a+c;y=b;width=c;height=d;}public bool Contains(Vector3 v)=>false;}
 public class Font{}
 public class RectOffset{}
 public enum TextClipping{Clip}
 public enum ScaleMode{StretchToFill}
 public class GUIStyle{public Font font;public bool richText;public TextClipping clipping;public RectOffset padding;public GUIStyle(GUIStyle s){}public static GUIStyle none;public Color color;public GUIStyle normal=>this;public Color textColor;public FontStyle fontStyle;public bool wordWrap;public int fontSize;public TextAnchor alignment;}
 public enum FontStyle{Bold,Normal} public enum TextAnchor{MiddleCenter} public enum FocusType{Passive}
 public static class GUIUtility{public static int hotControl;public static int GetControlID(FocusType f,Rect r)=>1;}
 public class GUIContent{public static GUIContent none;}
 public static class Texture2D{public static object whiteTexture;}
 public static class Screen{public static float width=1280,height=720;}
 public enum EventType{MouseDown,MouseDrag,MouseUp}
 public class Event{public static Event current=new();public EventType type;public Vector3 mousePosition;public void Use(){}}
 public class Matrix4x4{public static object Scale(Vector3 v)=>null;}
 public class GUI{
    public static Color color;public static GUI skin=new();public GUIStyle label;
    public static object matrix;public static void DrawTexture(Rect r,object o){}
    public static void Label(Rect r,string t,GUIStyle s){}
    public static void DrawTexture(Rect r,object o,ScaleMode mode,bool alpha,float aspect,Color color,float border,float radius){}
    public static float HorizontalSlider(Rect r,float value,float low,float high)=>value;
    public static float tapX=-1,tapY=-1;
    public static bool Button(Rect r,GUIContent c,GUIStyle s){
        if(tapX<r.x||tapX>=r.xMax||tapY<r.y||tapY>=r.y+r.height)return false;
        tapX=tapY=-1;
        return true;
    }
 }
}
