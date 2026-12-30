using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;

public class Lattice:MonoBehaviour{
 public const float s=.16f;
 public int id;
 public Dictionary<int,int> cells=new();
 public static int K(int x,int y,int z)=>x+512+(y+512)*1024+(z+512)*1048576;
 public static V P(int k)=>new V((k&1023)-512,((k>>10)&1023)-512,(k>>20)-512);
 static int[] inc={1,1024,1048576,-1,-1024,-1048576};
 static V[] normals={V.right,V.up,V.forward,V.left,V.down,V.back};
 public static Color Tint(int v)=>new Color((v>>16&255)/255f,(v>>8&255)/255f,(v&255)/255f,(v>>24)==5?0:1);
 public static Lattice Make(int i){
 var q=new GameObject("Block "+i).AddComponent<Lattice>();q.id=i;
 q.gameObject.AddComponent<MeshFilter>();q.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Salt.mat;
 return q;}
 Mesh mesh;
 void OnDestroy(){if(mesh)Destroy(mesh);}
 static List<V> verts=new(),norms=new();
 static List<Color32> cols=new();
 static List<int> tris=new();
 static int[] signs={-1,1,1,-1,-1};
 public void Build(bool collision=true){
 if(!mesh){mesh=new Mesh();mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;GetComponent<MeshFilter>().sharedMesh=mesh;}
 verts.Clear();norms.Clear();cols.Clear();tris.Clear();
 foreach(var pair in cells){
 int k=pair.Key,v=pair.Value;
 V p=P(k); var center=(p+V.one*.5f)*s;
 int hash=unchecked((k*73856093)^(k>>10)*19349663^(k>>20)*83492791);
 float variation=.90f+((hash>>8)&255)*.0007f;
 if(id<5&&p.y<3)variation*=.77f+.07f*p.y;
 Color baseC=Tint(v);baseC.r*=variation;baseC.g*=variation;baseC.b*=variation;
 for(int i=0;i<6;i++){
 int f=k+inc[i];if(cells.ContainsKey(f))continue;
 int u=(i+1)%3,w=(i+2)%3;
 V n=normals[i],a=normals[u],b=normals[w];
 int start=verts.Count;
 for(int j=0;j<4;j++){
 int su=signs[j],sw=signs[(j+3)%4]*(i>=3?-1:1);
 int dx=inc[u]*su,dz=inc[w]*sw;
 int occ=(cells.ContainsKey(f+dx)?1:0)+(cells.ContainsKey(f+dz)?1:0);
 if(occ==2||cells.ContainsKey(f+dx+dz))occ++;
 float ao=1-.19f*occ;
 var c=baseC;c.r*=ao;c.g*=ao;c.b*=ao;
 verts.Add(center+(n+su*a+sw*b)*(.5f*s));norms.Add(n);cols.Add(c);
 }
 tris.Add(start);tris.Add(start+1);tris.Add(start+2);tris.Add(start);tris.Add(start+2);tris.Add(start+3);
 }}
 mesh.Clear();mesh.SetVertices(verts);mesh.SetNormals(norms);mesh.SetColors(cols);mesh.SetTriangles(tris,0);
 if(!collision)return;
 if(!GetComponent<Rigidbody>()){
 var mc=GetComponent<MeshCollider>();if(!mc)mc=gameObject.AddComponent<MeshCollider>();
 mc.sharedMesh=null;
 if(cells.Count>0)mc.sharedMesh=mesh;
 }else Boxes();
 }
 void Boxes(){
 foreach(var old in GetComponents<BoxCollider>()){old.enabled=false;Destroy(old);}
 var left=new HashSet<int>(cells.Keys);
 foreach(int k in cells.Keys){
 if(!left.Remove(k))continue;
 int w=1,h=1,d=1;
 while(left.Remove(k+w))w++;
 bool Row(int t,int depth){
 for(int z=0;z<depth;z++)for(int x=0;x<w;x++)if(!left.Contains(t+x+z*1048576))return false;
 for(int z=0;z<depth;z++)for(int x=0;x<w;x++)left.Remove(t+x+z*1048576);
 return true;}
 while(Row(k+d*1048576,1))d++;
 while(Row(k+h*1024,d))h++;
 if(cells.Count>2000&&w*h*d<=2)continue; var bc=gameObject.AddComponent<BoxCollider>();
 bc.size=new V(w,h,d)*s;bc.center=P(k)*s+bc.size*.5f;
 }}
 public int Strength(int x,int z,int start,int end){
 int strength=100;
 for(int y=start;y<end;y++){
 int num=0;
 for(int i=0;i<3;i++)for(int j=0;j<4;j++)
 if(cells.TryGetValue(K(x+i,y,z+j),out int v)&&v>>24==3)num++;
 strength=Mathf.Min(strength,num);
 }return strength;
 }
 public int Cut(V point,float rad,V force){
 V local=transform.InverseTransformPoint(point)/s-V.one*.5f;
 int count=0;bool fire=false;
 int r=Mathf.CeilToInt(rad/s*1.4f);
 for(int x=(int)local.x-r;x<=(int)local.x+r;x++)
 for(int y=(int)local.y-r;y<=(int)local.y+r;y++)
 for(int z=(int)local.z-r;z<=(int)local.z+r;z++){
 int k=K(x,y,z);
 if(!cells.TryGetValue(k,out int v))continue;
 int type=v>>24;
 float rr=rad/s*R.Range(.86f,1.13f)*(type==3?.68f:type==2?1.22f:1);
 if((new V(x,y,z)-local).sqrMagnitude>rr*rr)continue;
 cells.Remove(k);count++;
 if(type==4)fire=true;
 if(count<6||count%Mathf.Max(4,count/12)==0&&count<350)
 Salt.I.Chip(transform.TransformPoint((P(k)+V.one*.5f)*s),Tint(v),force);
 }
 if(fire&&id==3)Salt.I.Ignite(point);
 return count;
 }
 public void Recheck(){
 if(cells.Count==0){gameObject.SetActive(false);return;}
 if(id==2||id==0){Build();return;}
 HashSet<int> seen=new();
 List<int> q=new();List<List<int>> detached=new();
 foreach(int k in cells.Keys){
 if(!seen.Add(k))continue;
 q.Clear();q.Add(k);bool attached=false;
 for(int i=0;i<q.Count;i++){
 int t=q[i];if(((t>>10)&1023)-512<=(id==4?-24:0))attached=true;
 foreach(int offset in inc)if(cells.ContainsKey(t+offset)&&seen.Add(t+offset))q.Add(t+offset);
 }
 if(!attached)detached.Add(new List<int>(q));
 }
 foreach(var part in detached)Drop(part,V.zero);
 Build();
 }
 public void Drop(List<int> part,V push){
 if(part.Count==0)return;
 var chunk=Make(0);
 foreach(int k in part){chunk.cells.Add(k,cells[k]);cells.Remove(k);}
 if(part.Count<12){
 foreach(var p in chunk.cells)Salt.I.Chip((P(p.Key)+V.one*.5f)*s,Tint(p.Value),push);
 Destroy(chunk.gameObject);return;}
 var body=chunk.gameObject.AddComponent<Rigidbody>();
 body.mass=Mathf.Clamp(part.Count*.35f,3,4500);
 chunk.Build();body.ResetCenterOfMass();body.ResetInertiaTensor();
 body.linearVelocity=push+R.insideUnitSphere*.35f;
 body.maxDepenetrationVelocity=2;body.angularVelocity=new V(push.z,.08f,-push.x)*.45f+R.insideUnitSphere*.12f;
 }
}
