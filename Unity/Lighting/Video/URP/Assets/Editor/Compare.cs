using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using System.IO;
#if HD
using UnityEngine.Rendering.HighDefinition;
#endif
public static class Compare {
 static Camera cam;
 static RenderTexture rt;
 static Texture2D tex;
 static int frame;
 static bool movie;
 static Quaternion rot;
 static Transform subject;
 static Vector3 pos;
 static Volume probeVolume; static ProbeVolumesOptions probes;
#if HD
 static UnityEngine.Rendering.HighDefinition.GlobalIllumination gi;
 static bool initial;
#endif
 [MenuItem("Light Lab/3 Capture comparison")]
 public static void Still(){Start(false);}
 [MenuItem("Light Lab/4 Capture movement")]
 public static void Movie(){Start(true);}
 static void Start(bool animate){
  if(rt)return;
  cam=Camera.main;rot=cam.transform.rotation;
  subject=GameObject.Find("Subject").transform;pos=subject.position;
#if !HD
  probeVolume=new GameObject("APV control").AddComponent<Volume>();
  probeVolume.isGlobal=true;probeVolume.priority=100;
  probes=probeVolume.profile.Add<ProbeVolumesOptions>();
#endif
#if HD
  Object.FindFirstObjectByType<Volume>().sharedProfile.TryGet(out gi);
  initial=gi.enable.value;
#endif
  rt=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
  tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
  frame=0;movie=animate;Directory.CreateDirectory("Results");
  EditorApplication.update+=Step;
 }
 static void Step(){
  var last=RenderTexture.active;
  try{
   int count=movie?96:32;int group=frame/count;int i=frame%count;
   float t=movie?Mathf.SmoothStep(0,1,(i-15)/80f):group/2;
   bool on=group%2==1;
#if HD
   gi.enable.value=on;cam.transform.rotation=Quaternion.Euler(0,33*t,0)*rot;
#else
   subject.position=pos+new Vector3(3*t,0,0);
   probes.intensityMultiplier.Override(on?1f:0f);
#endif
   cam.targetTexture=rt;cam.Render();cam.targetTexture=null;
   if(movie?i>=15:i==count-1){
    RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();
    string path="Results/"+(movie?"clip"+group+"_"+(i-15).ToString("D3"):"test"+group)+".png";
    File.WriteAllBytes(path,tex.EncodeToPNG());Debug.Log("LAB "+path+" "+GraphicsSettings.currentRenderPipeline+" "+QualitySettings.activeColorSpace);
   }
   if(++frame==count*(movie?2:4))End();
  }catch(System.Exception e){Debug.LogException(e);End();}
  finally{RenderTexture.active=last;}
 }
 static void End(){
  EditorApplication.update-=Step;cam.targetTexture=null;cam.transform.rotation=rot;
  subject.position=pos;if(probeVolume)Object.DestroyImmediate(probeVolume.gameObject);
#if HD
  gi.enable.value=initial;
#endif
  Object.DestroyImmediate(rt);Object.DestroyImmediate(tex);
  Debug.Log("LAB finished");
 }
}
