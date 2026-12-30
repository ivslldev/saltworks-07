using UnityEngine;
using V=UnityEngine.Vector3;
public partial class Salt{
 Material smoke;
 void Burst(V point,float radius,bool hot){
 if(!smoke){
 var tex=new Texture2D(64,64);
 for(int i=0;i<64;i++)for(int j=0;j<64;j++){
 float a=Mathf.Clamp01(1-new Vector2(i-32,j-32).magnitude/32);
 tex.SetPixel(i,j,new Color(1,1,1,a*a*(.7f+.6f*Mathf.PerlinNoise(i*.15f,j*.15f))));}
 tex.Apply();
 smoke=new Material(Shader.Find("Sprites/Default"));smoke.mainTexture=tex;}
 var p=new GameObject("Dust").AddComponent<ParticleSystem>();
 p.transform.position=point;
 p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
 var m=p.main;m.loop=false;m.playOnAwake=false;m.duration=.3f;
 m.startLifetime=new ParticleSystem.MinMaxCurve(.42f,hot?2.5f:1.1f);
 m.startSize=new ParticleSystem.MinMaxCurve(radius*.5f,radius*1.55f);
 m.startSpeed=new ParticleSystem.MinMaxCurve(radius*.35f,radius*1.9f);
 m.gravityModifier=hot?-.32f:-.08f;
 var e=p.emission;e.enabled=false;
 var shape=p.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=radius*.35f;
 var c=p.colorOverLifetime;c.enabled=true;
 var gr=new Gradient();
 gr.SetKeys(new[]{new GradientColorKey(hot?new Color(1,.95f,.54f):new Color(.89f,.76f,.59f),0),new GradientColorKey(hot?new Color(1,.32f,.035f):new Color(.8f,.69f,.59f),.19f),new GradientColorKey(hot?new Color(.19f,.16f,.15f):new Color(.68f,.6f,.52f),.46f)},new[]{new GradientAlphaKey(.86f,0),new GradientAlphaKey(.47f,.43f),new GradientAlphaKey(0,1)});
 c.color=gr;
 p.GetComponent<ParticleSystemRenderer>().sharedMaterial=smoke;
 p.Play();p.Emit(hot?130:38);Destroy(p.gameObject,3);
 }
}
