import bpy,os,random,math
r=random.Random(923)
from pathlib import Path
root = Path(__file__).resolve().parents[1]
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
bpy.context.scene.name='Saltworks'
groups={}
def b(x,y,z,w,h,d,c,m=1):
 groups.setdefault(g,[]).append((x,y,z,w,h,d,c,m))
ink='28383c'; ivory='f0dfbb'; red='b4472d'; sea='258688'; wood='996044'; gold='ffae26'; metal='57646a'; glass='72c4ce'
for g,y in [(1,0),(2,21)]:
 for z in [0,44]:
  b(-32,y,z,65,19,2,'d7b683' if g==1 else sea)
  for i in range(0,19,3):b(-32,y+i,z,65,1,2,'ca9e73' if g==1 else '257777')
  for x in [-23,11]:
   b(x,y+5,z,13,10,2,'000000',0)
   b(x-1,y+4,z-1,15,1,4,ivory,2)
   b(x-1,y+15,z-1,15,1,4,ivory,2)
   for u in [x-1,x+6,x+13]:b(u,y+5,z,1,10,2,ink,2)
   b(x,y+11,z,13,1,2,ink,2)
   for i in range(6):b(x-1,y+16+i//3,z-3+i//2,15,1,1,red if i%3 else 'e76437',2)
 for x in [-32,31]:
  b(x,y,2,2,19,42,sea if g==2 else 'd0ac7c')
  for z in [8,27]:
   b(x,y+5,z,2,10,12,ink,0)
   b(x,y+4,z-1,2,1,14,ivory,2)
   b(x,y+5,z+6,2,10,1,ink,2)
 for x in [-32,-1,30]:
  for z in [-1,43]:
   b(x,y,z,3,19,4,red,3)
   for i in [1,3,14,17]:b(x,y+i,z,3,1,4,gold if i!=3 else ink,3)
 for z in [0,44]: b(-32,y+18,z,65,1,2,ink,2)
 # benches, shelving and tool cases
 for x,z in [(-25,17),(9,31)]:
  for dx in [0,13]:
   for dz in [0,5]:b(x+dx,y,z+dz,1,6,1,ink,2)
  b(x,y+6,z,14,1,6,wood,2)
  b(x+2,y+7,z+1,6,3,4,red,2)
  b(x+4,y+10,z+2,2,1,2,ink,2)
  b(x+10,y+7,z+2,2,6,2,'4baead',2)
 for x in [-27,-12]:
  for i in [0,13]:b(x+i,y,40,1,15,2,ink,2)
  for j in [0,5,10,15]:
   b(x,y+j,38,14,1,5,wood,2)
   if j<15:
    for i in range(3):b(x+i*4+1,y+j+1,39,3,r.randrange(2,5),3,r.choice([red,ivory,sea,gold]),2)
g=1
for i in range(21):b(21,i,3+int(i*1.65),9,1,3,wood,2)
b(29,0,3,1,19,35,wood,2)
g=2
b(-33,19,-2,67,2,50,wood,2)
b(20,19,12,11,2,26,wood,0)
for z in range(-2,48,3):
 b(-33,20,z,53,1,1,'b57b53',2)
for z in [-3,46]:
 b(-34,19,z,69,2,2,ivory,2)
for z in range(-4,50):
 h=40+min(z+4,49-z)//3
 b(-35,h,z,71,2,1,'23484d' if z%3 else '38666a',2)
 if 0<=z<=45:
  for x in [-32,31]:b(x,40,z,2,h-39,1,sea,2)
for x in range(-35,36,7):
 for z in range(-4,50):b(x,42+min(z+4,49-z)//3,z,1,1,1,'467477',3)
b(-27,44,26,6,12,6,red)
b(-28,55,25,8,2,8,ink,3)
# facade insignia
b(-8,25,-2,17,12,2,ink,2)
for i,row in enumerate(['1110111','1010001','1010010','1010100','1110100']):
 for j,v in enumerate(row):
  if v=='1':b(-6+j*2,34-2*i,-3,2,2,1,gold,5)
g=3
for x in [-109,-78]:
 for z in [-27,0]:b(x,0,z,3,21,3,red,3)
b(-115,21,-34,46,2,44,ivory,2)
b(-115,23,-34,46,2,44,red,2)
for x in [-107,-81]:
 b(x,0,-18,7,10,6,red,4)
 b(x,6,-19,7,4,1,ivory,2)
 b(x+1,7,-20,5,2,1,ink,2)
 b(x-1,10,-19,9,1,8,gold,2)
for i in range(4):b(-108+i*9,0,4,8,11,7,'dd5322',4)
g=4
for x in range(69,164):
 b(x,0,-49,1,2,26,wood if x%4 else 'b68559',2)
 if x%6==0:
  for z in [-49,-24]:b(x,2,z,1,6,1,ink,3)
for z in [-49,-24]:b(69,8,z,95,1,1,gold,2)
for x in [75,109,153]:
 for z in [-47,-28]:b(x,-24,z,4,24,4,red,3)
# salt cedars and windfall
g=5
for x,z,h in [(-47,8,48),(48,10,43),(60,48,57),(-58,65,56),(-20,89,58),(21,94,68),(-76,-69,39),(48,-84,38)]:
 b(x,0,z,3,h,3,'674e36',2)
 for i in range(9):
  dx=r.randrange(-10,11);dz=r.randrange(-7,8);y=h-r.randrange(0,15)
  b(min(x,x+dx),y,z,abs(dx)+2,2,2,wood,2)
  b(x+dx,y,min(z,z+dz),2,2,abs(dz)+2,wood,2)
  for j in range(7):
   b(x+dx+r.randrange(-4,3),y+r.randrange(-2,4),z+dz+r.randrange(-4,3),r.randrange(3,7),r.randrange(2,5),r.randrange(3,7),r.choice(['325739','5e8936','6e913f','93ad46','49763b']),2)
for x,z in [(-43,0),(43,0),(-25,-7),(24,-7),(-66,-9),(58,28),(185,-24),(-116,-38)]:
 for i in range(42):
  xx=x+r.randint(-9,9);zz=z+r.randint(-3,3)
  h=r.randint(1,5)
  b(xx,0,zz,2,h,2,r.choice(['507536','667e32','93a143','394f31']),2)
  if i%4==0:b(xx,h,zz,1,1,1,r.choice([gold,ivory,'e75a23']),2)
g=6
for z in [63,-107]:
 for x in range(-123,66,12):
  b(x,0,z,2,11,2,wood,2)
  for y in (3,9):b(x,y,z,12,1,1,'b28256',2)
for x in [-58,58]:
 b(x,0,-13,2,53,2,wood,2)
 b(x-4,47,-13,11,2,2,ink,3)
 for i in [-4,5]:b(x+i,49,-13,2,3,2,ivory,3)
 b(x,29,-18,2,2,6,ink,3)
 b(x-1,28,-19,4,1,4,'ffe193',5)
for x in range(-57,59):
 b(x,48+int(4*(x/58)**2),-13,1,1,1,ink,3)
for x,z in [(-36,-6),(35,-9),(-58,14),(-66,-22),(45,27),(-20,52)]:
 b(x,0,z,6,8,6,red,4)
 for y in [1,6]:b(x,y,z,6,1,6,ivory,2)
 b(x,8,z,6,1,6,metal,3)
 b(x+1,9,z+1,1,1,1,ink,3)
for x,z in [(-47,-10),(38,18),(-57,18),(-40,31)]:
 b(x,0,z,8,7,8,'bd8450',2)
 for i in [0,7]:
  b(x+i,0,z,1,8,8,wood,2)
  b(x,0,z+i,8,8,1,wood,2)
 for i in range(8):b(x+i,i,z-1,1,1,1,'e0af7b',2)
g=1
for x in [-29,26]:
 b(x,0,-2,2,18,1,metal,3)
 for i in [2,12,16]:b(x-1,i,-2,4,1,1,ink,3)
 b(x-1,14,-3,4,2,2,'ffda86',5)
for x in [-15,14]:
 b(x,17,20,2,2,1,ink,2)
 b(x-3,16,19,8,1,3,ink,2)
 b(x-2,15,19,6,1,3,'ffd380',5)
g=2
for x in [-32,31]:
 for z in range(1,44,5):b(x,38,z,2,4,2,ivory,2)


g=9
b(-1,-16,-1,2,29,2,wood,2)
for i in range(10):b(-1,-15+i,-1,2,1,2,ink if i%3 else gold,2)
b(-7,10,-3,15,6,6,ink,3)
for x in [-8,7]:b(x,10,-3,2,6,6,'98a5aa',3)
b(-2,9,-3,4,8,6,gold,3)
b(-1,12,-4,2,2,1,ink,3)
mats={}
with open(root / 'Assets' / 'Resources' / 'port.txt', 'w', encoding='utf-8') as f:
 for g,boxes in groups.items():
  verts=[];faces=[];cols=[]
  for x,y,z,w,h,d,c,m in boxes:
   f.write(' '.join(map(str,[g,x,y,z,w,h,d,c,m]))+'\n')
   if m==0:continue
   n=len(verts)
   verts.extend([((x+i*w)*.16,-(z+k*d)*.16,(y+j*h)*.16) for i,j,k in [(0,0,0),(1,0,0),(1,0,1),(0,0,1),(0,1,0),(1,1,0),(1,1,1),(0,1,1)]])
   for a in [(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)]:
    faces.append(tuple(n+i for i in a));cols.append(c)
  mesh=bpy.data.meshes.new('Assembly%d'%g);mesh.from_pydata(verts,[],faces)
  obj=bpy.data.objects.new(['','Workshop','Loft','Fuel','Viaduct','','','','','Breaker'][g],mesh)
  bpy.context.collection.objects.link(obj)
  palette=sorted(set(cols))
  for c in palette:
   if c not in mats:
    mat=bpy.data.materials.new(c);mat.diffuse_color=[(v/255)**2.2 for v in bytes.fromhex(c)]+[1];mats[c]=mat
   mesh.materials.append(mats[c])
  for p,c in zip(mesh.polygons,cols):p.material_index=palette.index(c)
bpy.ops.wm.save_as_mainfile(filepath=str(root / 'Source' / 'Saltworks.blend'))
result=dict(models=len(groups),boxes=sum(map(len,groups.values())))
