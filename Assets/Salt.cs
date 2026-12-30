using UnityEngine;
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
public partial class Salt:MonoBehaviour{
 public static Salt I;
 public static Material mat;
 Camera cam;
 CharacterController motor;
 Transform hand;
 Lattice[] map=new Lattice[10];
 Light sun;
 AudioSource speaker;
 AudioClip thud,boom,plink;
 float yaw,pitch,vy,shake,hitTime=-5,timer,flash;
 int tool,score,posts=6;
 bool collapsed,lit,hidden,win;
 Transform relay;
 V start=new V(-.97f,.03f,-8.4f);
 const float s=.16f;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){
 if(I)return;
 foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None))l.enabled=false;
 foreach(var camera in FindObjectsByType<Camera>(FindObjectsSortMode.None))camera.gameObject.SetActive(false);
 new GameObject("Saltworks").AddComponent<Salt>();
 }
 void Awake(){
 I=this;
 Application.runInBackground=true;QualitySettings.vSyncCount=0;Application.targetFrameRate=100;
 QualitySettings.antiAliasing=4;QualitySettings.shadows=ShadowQuality.All;
 QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
 QualitySettings.shadowDistance=64;QualitySettings.shadowCascades=4;QualitySettings.pixelLightCount=8;
 Physics.gravity=V.down*14;
 R.InitState(917);
 mat=new Material(Resources.Load<Shader>("Salt"));
 RenderSettings.skybox=new Material(Resources.Load<Shader>("Dawn"));
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
 RenderSettings.ambientSkyColor=new Color(.52f,.63f,.75f);
 RenderSettings.ambientEquatorColor=new Color(.275f,.295f,.36f);
 RenderSettings.ambientGroundColor=new Color(.22f,.18f,.15f);
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.019f;RenderSettings.fogColor=new Color(.91f,.82f,.69f);
 sun=new GameObject("Late shift").AddComponent<Light>();sun.type=LightType.Directional;
 sun.transform.rotation=Quaternion.LookRotation(new V(.68f,-.72f,1));sun.color=new Color(1,.855f,.66f);sun.intensity=1.15f;
 sun.shadows=LightShadows.Soft;sun.shadowBias=.025f;sun.shadowNormalBias=.18f;sun.shadowStrength=.92f;
 RenderSettings.sun=sun;
 gameObject.layer=2;Physics.IgnoreLayerCollision(2,2);motor=gameObject.AddComponent<CharacterController>();motor.height=1.74f;motor.center=V.up*.87f;motor.radius=.29f;motor.stepOffset=.35f;motor.skinWidth=.025f;
 cam=new GameObject("View").AddComponent<Camera>();cam.transform.SetParent(transform,false);cam.transform.localPosition=V.up*1.57f;
 cam.nearClipPlane=.025f;cam.farClipPlane=150;cam.fieldOfView=68;cam.renderingPath=RenderingPath.Forward;
 cam.gameObject.AddComponent<AudioListener>();speaker=gameObject.AddComponent<AudioSource>();
 thud=Sound(.34f,89,13);boom=Sound(1.7f,48,3);plink=Sound(.6f,920,6);
 Ground();
 ResetMap();
 Lock(true);
 }
 void Lock(bool yes){Cursor.lockState=yes?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!yes;}
 static AudioClip Sound(float seconds,float freq,float decay){
 int n=(int)(44100*seconds);var a=new float[n];float prev=0,phase=0;
 for(int i=0;i<n;i++){float t=i/44100f;prev=Mathf.Lerp(prev,R.Range(-1f,1f),freq<55?.045f:.38f);
 phase+=6.283f*freq/44100*(1+.9f*Mathf.Exp(-t*24));
 a[i]=Mathf.Clamp((Mathf.Sin(phase)*.6f+prev*(freq>500?.18f:3)+Mathf.Sin(phase*2.17f)*.25f)*Mathf.Exp(-t*decay),-1,1);}
 var c=AudioClip.Create("Impact",n,1,44100,false);c.SetData(a,0);return c;
 }
 GameObject Block(V p,V size,Color tint,bool solid=true){
 var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.transform.position=p;o.transform.localScale=size;
 var rend=o.GetComponent<Renderer>();rend.sharedMaterial=mat;
 var mp=new MaterialPropertyBlock();mp.SetColor("_Color",tint);rend.SetPropertyBlock(mp);
 if(!solid){o.GetComponent<Collider>().enabled=false;Destroy(o.GetComponent<Collider>());}
 return o;
 }
 public static Color Hex(string c)=>Lattice.Tint(Convert.ToInt32(c,16));
 Light Glow(V p,Color c,float intensity,float range){
 var a=new GameObject("Beacon").AddComponent<Light>();a.type=LightType.Point;a.transform.position=p;a.color=c;a.range=range;a.intensity=intensity;return a;}
 void Ground(){
 Block(new V(-15,-2,0),new V(54,4,65),Hex("837971"));
 Block(new V(38,-2,0),new V(26,4,65),Hex("88847a"));
 Block(new V(18,-4.2f,0),new V(14,.5f,65),Hex("33434b"));
 Block(new V(0,-2.2f,0),new V(160,.1f,160),Hex("36838b"),false);
 Block(new V(-13,.005f,-6),new V(49,.01f,5.8f),Hex("4a5052"));
 for(int i=-18;i<6;i++)Block(new V(i*2,.017f,-6),new V(1.1f,.01f,.11f),Hex("fadb96"),false);
 for(int i=0;i<54;i++){
 float t=6.283f*i/54,dist=R.Range(46,68);
 float h=R.Range(8,22);
 Block(new V(Mathf.Sin(t)*dist,h*.5f-4,Mathf.Cos(t)*dist),new V(R.Range(8,17),h,R.Range(10,18)),Hex("465c61"),false);}
 for(int side=-1;side<=1;side+=2){
 Glow(new V(side*4.37f,2.39f,-.71f),new Color(1,.51f,.19f),2.25f,2.8f);
 Glow(new V(side*9.2f,4.3f,-3),new Color(1,.67f,.31f),2.35f,5);
 }
 for(int i=0;i<130;i++){
 float x=R.Range(-10,11f),z=R.Range(-11,12f);
 if(z< -3&&z> -9)continue;
 Block(new V(x,.004f,z),new V(R.Range(.1f,.86f),.007f,R.Range(.1f,.35f)),Hex("675f57"),false);
 }
 for(int i=0;i<200;i++)Block(new V(R.Range(12,25),-2.135f,R.Range(-25,25)),new V(R.Range(.3f,2.1f),.018f,R.Range(.04f,.19f)),Hex(i%2==0?"61abb0":"35929b"),false);
 Glow(new V(2,2,3.7f),new Color(1,.48f,.19f),2.2f,5.5f);
 Glow(new V(-3,5.4f,3.5f),new Color(1,.65f,.25f),2,6);
 }
 void ResetMap(){
 CancelInvoke();foreach(var fx in FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))Destroy(fx.gameObject);foreach(var a in FindObjectsByType<Lattice>(FindObjectsInactive.Include,FindObjectsSortMode.None)){a.gameObject.SetActive(false);Destroy(a.gameObject);}
 foreach(var o in junk)if(o){o.SetActive(false);Destroy(o);}junk.Clear();
 if(relay)Destroy(relay.gameObject);
 R.InitState(917);
 foreach(string line in Resources.Load<TextAsset>("port").text.Split('\n')){
 if(string.IsNullOrWhiteSpace(line))continue;
 string[] a=line.Trim().Split(' ');int g=int.Parse(a[0]);
 if(!map[g]||!map[g].gameObject.activeSelf)map[g]=Lattice.Make(g);
 var list=map[g].cells;int x=int.Parse(a[1]),y=int.Parse(a[2]),z=int.Parse(a[3]),w=int.Parse(a[4]),h=int.Parse(a[5]),d=int.Parse(a[6]);
 int m=int.Parse(a[8]),color=Convert.ToInt32(a[7],16)+(m<<24);
 for(int i=x;i<x+w;i++)for(int j=y;j<y+h;j++)for(int k=z;k<z+d;k++){
 int key=Lattice.K(i,j,k);
 if(m==0)list.Remove(key);else list[key]=color;}
 }
 for(int i=1;i<map.Length;i++)if(map[i])map[i].Build(i!=9);
 hand=map[9].transform;hand.SetParent(cam.transform,false);hand.localScale=V.one*.104f;
 hand.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 relay=Block(new V(-1,3.97f,3.5f),new V(.6f,.74f,.57f),Hex("ffd23c")).transform;
 var rb=relay.gameObject.AddComponent<Rigidbody>();rb.mass=24;
 Glow(relay.position+V.up*.6f,new Color(1,.64f,.06f),3,3).transform.SetParent(relay,true);
 motor.enabled=false;transform.position=start;motor.enabled=true;pitch=-6;yaw=0;vy=0;
 score=tool=0;posts=6;collapsed=lit=win=false;timer=shake=flash=0;hitTime=-5;bridgeCut=false;
 Look();Debug.Log("Saltworks ready "+map[2].cells.Count);
 }
 void Look(){
 transform.rotation=Quaternion.Euler(0,yaw,0);
 cam.transform.localRotation=Quaternion.Euler(pitch,0,0)*Quaternion.Euler(R.insideUnitSphere*shake);
 float swing=Mathf.Sin(Mathf.PI*Mathf.Clamp01((Time.time-hitTime)/.39f));
 hand.localPosition=new V(.335f-.24f*swing,-.315f-.075f*swing,.58f+.15f*swing);
 hand.localRotation=Quaternion.Euler(14+swing*79,18, -13+34*swing);
 }
 void Move(V move,bool jump){
 if(motor.isGrounded&&vy<0)vy=-2;
 if(jump&&motor.isGrounded)vy=6.4f;
 vy-=Time.deltaTime*15;
 motor.Move((transform.TransformDirection(move)+V.up*vy)*Time.deltaTime);
 if(transform.position.y< -1.75f){motor.enabled=false;transform.position=start;motor.enabled=true;vy=0;}
 }
 void Update(){
 timer+=Time.deltaTime;shake=Mathf.MoveTowards(shake,0,Time.deltaTime*10);flash=Mathf.MoveTowards(flash,0,Time.deltaTime*4);
 if(Input.GetKeyDown(KeyCode.Escape))Lock(false);
 if(Input.GetKeyDown(KeyCode.R))ResetMap();
 if(Input.GetKeyDown(KeyCode.H))hidden=!hidden;
 if(Input.GetKeyDown(KeyCode.Alpha1))tool=0;if(Input.GetKeyDown(KeyCode.Alpha2))tool=1;
 if(Input.GetKeyDown(KeyCode.F12))Capture("shot"+DateTime.Now.ToString("HHmmss"));
 bool active=Cursor.lockState==CursorLockMode.Locked;
 if(!active&&Input.GetMouseButtonDown(0)){Lock(true);return;}
 if(active){yaw+=Input.GetAxisRaw("Mouse X")*2.35f;pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2.35f,-88,88);}
 Look();
 Move(V.ClampMagnitude(new V(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")),1)*(Input.GetKey(KeyCode.LeftShift)?7:4.3f),Input.GetKeyDown(KeyCode.Space));
 if(active&&(Input.GetMouseButton(0)||Input.GetMouseButton(1)))Strike(tool==1||Input.GetMouseButton(1));
 if(relay.position.y< -3)relay.position=start+V.up; if(!win&&V.Distance(cam.transform.position,relay.position)<2.1f){finish=timer;win=true;relay.gameObject.SetActive(false);speaker.PlayOneShot(plink);}
 }
 Queue<GameObject> junk=new();
 public void Chip(V p,Color c,V force){
 while(junk.Count>=220){var old=junk.Dequeue();if(old)Destroy(old);}
 float sz=R.Range(.048f,.166f);
 var a=Block(p,new V(sz,sz*R.Range(.5f,1.3f),sz),c);
 a.layer=2;var rb=a.AddComponent<Rigidbody>();rb.mass=.09f;
 rb.linearVelocity=R.insideUnitSphere*3+V.up*2+force;rb.angularVelocity=R.insideUnitSphere*14;
 junk.Enqueue(a);Destroy(a,9);
 }
 public void Ignite(V p){
 if(lit)return;lit=true;
 det=p;Invoke(nameof(Chain),.26f);}
 V det;
 void Chain(){
 if(lit){Damage(new V(-14.7f,1,-.6f),6.7f,true);}}
 bool bridgeCut;
 public void Strike(bool blast){
 if(Time.time-hitTime<(blast?.59f:.39f))return;
 hitTime=Time.time;
 if(Physics.Raycast(cam.transform.position,cam.transform.forward,out var hit,blast?75:3.6f,~4)){
 Debug.Log("Strike "+hit.collider.name+" "+hit.point+" from "+cam.transform.position);Damage(hit.point,blast?2.35f:.79f,blast);
 }else{Debug.Log("Miss "+cam.transform.forward+" "+cam.transform.position);speaker.pitch=1.3f;speaker.PlayOneShot(thud,.18f);}
 }
 void Damage(V pos,float radius,bool blast){
 shake=blast?2.4f:.74f;speaker.pitch=R.Range(.85f,1.18f);
 speaker.PlayOneShot(blast?boom:thud,.9f);
 Burst(pos,radius,blast);if(blast){flash=.35f;var flare=Glow(pos+V.up*.6f,new Color(1,.44f,.1f),14,radius*3);Destroy(flare.gameObject,.15f);}
 var all=FindObjectsByType<Lattice>(FindObjectsSortMode.None);
 foreach(var a in all){
 if(a.id==9||a.cells.Count==0||a.GetComponent<Renderer>().bounds.SqrDistance(pos)>radius*radius*1.75f)continue;
 int lost=a.Cut(pos,radius,blast?V.up*3:-cam.transform.forward);
 if(lost==0)continue;
 score+=lost;
 if(a.id==4&&!bridgeCut&&a.Strength(109,-47,-24,0)+a.Strength(109,-28,-24,0)<21){
 bridgeCut=true;
 foreach(int k in a.cells.Keys.ToList()){
 V p=Lattice.P(k);
 if(p.y>=0&&(p.x==85||p.x==108||p.x==114||p.x==144))a.cells.Remove(k);
 }}
 a.Recheck();
 }
 Support(pos);
 }
 void Support(V point){
 if(collapsed)return;
 int load=0;posts=0;V centroid=V.zero;
 foreach(int x in new[]{-32,-1,30})foreach(int z in new[]{-1,43}){
 int n=map[1].Strength(x,z,0,18);load+=n;
 if(n>3)posts++;
 centroid+=new V(x,0,z-21)*n;
 }
 centroid/=Mathf.Max(1,load);
 if(load>40&&Mathf.Abs(centroid.z)<10&&Mathf.Abs(centroid.x)<12)return;
 collapsed=true;Burst(new V(0,1,2),3,false);shake=3;var upper=map[2];V dir=-centroid.normalized;
 if(dir.sqrMagnitude<.1f)dir=(point-new V(0,point.y,3.5f)).normalized;
 var lower=map[1];
 foreach(int k in lower.cells.Keys.ToList()){
 var p=Lattice.P(k);
 if(p.y>R.Range(3,7)&&(lower.cells[k]>>24!=3||V.Dot(dir,new V(p.x,0,p.z-21))>0)){
 if(R.value<.009f)Chip(p*s,Lattice.Tint(lower.cells[k]),dir*3);
 lower.cells.Remove(k);}
 }
 lower.Recheck();
 var pieces=new List<int>[6];for(int i=0;i<6;i++)pieces[i]=new();
 foreach(int k in upper.cells.Keys){
 var p=Lattice.P(k);
 pieces[(p.x< -10?0:p.x>10?2:1)+(p.z>21?3:0)].Add(k);}
 foreach(var part in pieces)upper.Drop(part,dir*1.65f+V.down*.85f);
 upper.gameObject.SetActive(false);
 speaker.PlayOneShot(boom);
 }
}
