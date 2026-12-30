using UnityEngine;
using System.IO;
using V=UnityEngine.Vector3;
public partial class Salt {
 void Capture(string name){
 string dir=Path.Combine(Application.dataPath,"../Shots");
 Directory.CreateDirectory(dir);
 var rt=RenderTexture.GetTemporary(1600,900,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
 var prev=RenderTexture.active;
 cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
 var t=new Texture2D(1600,900,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1600,900),0,0);t.Apply();
 cam.targetTexture=null;RenderTexture.active=prev;
 File.WriteAllBytes(Path.Combine(dir,name+".png"),t.EncodeToPNG());Destroy(t);RenderTexture.ReleaseTemporary(rt);
 }
 GUIStyle font;
 void Label(float x,float y,string t,int size,Color c,TextAnchor anchor=TextAnchor.MiddleLeft){
 font.fontSize=size;font.alignment=anchor;font.normal.textColor=c;
 GUI.Label(new Rect(x,y,550,36),t,font);}
 void RectC(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void OnGUI(){
 if(hidden)return;
 font??=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold};
 float sc=Mathf.Clamp(Screen.height/850f,.72f,1.7f),w=Screen.width/sc,h=Screen.height/sc;
 GUI.matrix=Matrix4x4.Scale(new V(sc,sc,1));
 var amber=new Color(1,.74f,.23f);var black=new Color(.035f,.073f,.081f,.87f);
 RectC(25,25,337,73,black);RectC(25,25,4,73,amber);
 Label(44,29,"СОЛЬ   /   07      •      "+(win?"ГОТОВО":"МАСТЕРСКАЯ"),15,amber);
 Label(44,55,win?"Модуль добыт за "+finish.ToString("F1")+" с":"Забери модуль на втором этаже",17,Color.white);
 RectC(24,h-84,276,58,black);
 Label(42,h-81,(tool==0?"1   КУВАЛДА":"2   ИМПУЛЬС")+"      /      "+score,18,Color.white);
 for(int i=0;i<6;i++)RectC(43+i*40,h-42,34,5,i<posts&&!collapsed?amber:Color.gray);
 RectC(w/2-2,h/2-2,4,4,Color.white);
 if(!win){
 var loc=cam.WorldToScreenPoint(relay.position)/sc;
 if(loc.z>0){float x=Mathf.Clamp(loc.x,30,w-30),y=Mathf.Clamp(h-loc.y,70,h-65);
 Label(x-275,y-20,"◆",23,amber,TextAnchor.MiddleCenter);
 Label(x-275,y+1,Mathf.RoundToInt(loc.z)+" м",14,Color.white,TextAnchor.MiddleCenter);}
 }
 if(flash>0)RectC(0,0,w,h,new Color(1,.72f,.38f,flash));
 GUI.matrix=Matrix4x4.identity;
 }
 float finish;
}
