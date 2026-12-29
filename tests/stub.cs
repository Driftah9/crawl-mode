using System;using System.Collections.Generic;using System.Linq;using System.Text;
[Flags]public enum UpdateType{Terminal=1,Update10=64}
public enum UpdateFrequency{None,Update10}
public enum ContentType{NONE,TEXT_AND_IMAGE}
public struct Vector3D{public double X,Y,Z;public Vector3D(double x,double y,double z){X=x;Y=y;Z=z;}public double Length(){return Math.Sqrt(Dot(this,this));}public static double Dot(Vector3D a,Vector3D b){return a.X*b.X+a.Y*b.Y+a.Z*b.Z;}public static Vector3D operator-(Vector3D a,Vector3D b){return new Vector3D(a.X-b.X,a.Y-b.Y,a.Z-b.Z);}public static Vector3D operator+(Vector3D a,Vector3D b){return new Vector3D(a.X+b.X,a.Y+b.Y,a.Z+b.Z);}public static Vector3D operator*(Vector3D a,double k){return new Vector3D(a.X*k,a.Y*k,a.Z*k);}}
public struct Vector3{public float X,Y,Z;}
public struct Vector2{public float X,Y;}
public struct MyShipVelocities{public Vector3D LinearVelocity,AngularVelocity;}
public struct Mass{public float PhysicalMass;}
public struct MatrixD{public bool Axle;public double A,Rl;public Vector3D Up{get{return Axle?new Vector3D(Math.Cos(A),0,Math.Sin(A)):new Vector3D(Math.Sin(Rl),Math.Cos(Rl),0);}}public Vector3D Forward{get{return new Vector3D(0,0,-1);}}public Vector3D Right{get{return new Vector3D(Math.Cos(Rl),-Math.Sin(Rl),0);}}public Vector3D Down{get{return new Vector3D(-Math.Sin(Rl),-Math.Cos(Rl),0);}}}
public struct Vector3I{public int X,Y,Z;public static Vector3I operator-(Vector3I a,Vector3I b){return new Vector3I{X=a.X-b.X,Y=a.Y-b.Y,Z=a.Z-b.Z};}}
public class IMyCubeGrid{public float GridSize=2.5f;}
public struct DefId{public string SubtypeId;}
public struct MyIniKey{public string Section,Name;}
public class Prop{public float lo,hi;public Prop AsFloat(){return this;}public float GetMinimum(object b){return lo;}public float GetMaximum(object b){return hi;}}
public class IMyTerminalBlock{public Vector3I Min,Max=new Vector3I{X=2,Y=0,Z=2};public static IMyCubeGrid One=new IMyCubeGrid();public IMyCubeGrid CubeGrid=One;public string CustomName="",CustomData="";public long EntityId;public bool gone,IsFunctional=true;public Vector3D pos;public MatrixD WorldMatrix;public Vector3D GetPosition(){return pos;}public bool IsSameConstructAs(IMyTerminalBlock b){return true;}
public Dictionary<string,float> p=new Dictionary<string,float>();public float MinH=-1.5f,MaxH=1.3f;public DefId BlockDefinition=new DefId{SubtypeId="Suspension3x3"};public Prop GetProperty(string s){return s=="Height"?new Prop{lo=MinH,hi=MaxH}:p.ContainsKey(s)?new Prop():null;}public float GetValueFloat(string s){return p[s];}public void SetValueFloat(string s,float f){p[s]=f;}}
public class IMyGyro:IMyTerminalBlock{public float GyroPower=1,Pitch,Yaw,Roll;public bool GyroOverride,IsWorking=true;}
public class IMyMotorSuspension:IMyTerminalBlock{public bool Steering=true;public float Height{get;set;}public float Strength{get;set;}public float Power=60;public float Friction{get{return 50;}}public bool Propulsion=true;public IMyTerminalBlock Top=new IMyTerminalBlock{BlockDefinition=new DefId{SubtypeId="RealWheel"}};}
public class IMyShipController:IMyTerminalBlock{public bool IsMainCockpit;public bool IsUnderControl;public Vector3 MoveIndicator;public Vector2 RotationIndicator;public float RollIndicator;public Vector3D av;public double side;public double speed;public int dir=1;public MyShipVelocities GetShipVelocities(){return new MyShipVelocities{LinearVelocity=new Vector3D(side,.05,-speed*dir),AngularVelocity=av};}public double GetShipSpeed(){return speed;}public float m=250000;public Mass CalculateShipMass(){return new Mass{PhysicalMass=m};}public Vector3D grav=new Vector3D(0,-2.5,0);public Vector3D GetNaturalGravity(){return grav;}}
public class IMyTextSurface{public ContentType ContentType;public string Font;public float FontSize,TextPadding;public Vector2 SurfaceSize=new Vector2{X=512,Y=320};public Vector2 MeasureStringInPixels(StringBuilder b,string f,float k){var l=b.ToString().Split('\n');return new Vector2{X=l.Max(q=>q.Length)*19.5f,Y=l.Length*28.8f};}public string t;public void WriteText(string s){t=s;}}
public class PB:IMyTerminalBlock{public IMyTextSurface s=new IMyTextSurface();public IMyTextSurface GetSurface(int i){return s;}}
public class Grp{public GTS g;public void GetBlocksOfType<T>(List<T> l,Func<T,bool> f)where T:class{g.GetBlocksOfType(l,f);}}
public class GTS{public List<IMyTerminalBlock> b=new List<IMyTerminalBlock>();public void GetBlocksOfType<T>(List<T> l,Func<T,bool> f)where T:class{l.Clear();l.AddRange(b.Where(x=>!x.gone).OfType<T>().Where(f));}public Grp GetBlockGroupWithName(string n){return n=="G"?new Grp{g=this}:null;}public IMyTerminalBlock GetBlockWithId(long i){return b.FirstOrDefault(x=>x.EntityId==i&&!x.gone);}public bool CanAccess(IMyTerminalBlock x){return !x.gone;}}
public class RT{public UpdateFrequency UpdateFrequency;}
public struct V{public string s;public string ToString(string d){return s??d;}public float ToSingle(float d){return s==null?d:float.Parse(s);}public bool ToBoolean(bool d){return s==null?d:bool.Parse(s);}public int ToInt32(int d){return s==null?d:int.Parse(s);}public long ToInt64(long d){return s==null?d:long.Parse(s);}}
public class MyIni{SortedDictionary<string,Dictionary<string,string>> d=new SortedDictionary<string,Dictionary<string,string>>();
public void Clear(){d.Clear();}public bool TryParse(string t){d.Clear();string c=null;foreach(var l in (t??"").Split('\n')){if(l.StartsWith("---"))break;if(l==""||l[0]==';')continue;if(l[0]=='['){c=l.Trim('[',']');d[c]=new Dictionary<string,string>();}else{if(c==null)return false;var k=l.Split(new[]{'='},2);d[c][k[0]]=k[1];}}return true;}
public bool ContainsKey(string s,string k){return d.ContainsKey(s)&&d[s].ContainsKey(k);}public void Set(string s,string k,bool v){Set(s,k,v?"true":"false");}public bool ContainsSection(string s){return d.ContainsKey(s);}public void Set(string s,string k,string v){if(!d.ContainsKey(s))d[s]=new Dictionary<string,string>();d[s][k]=v;}public void Set(string s,string k,float v){Set(s,k,v.ToString("R"));}public void Set(string s,string k,int v){Set(s,k,""+v);}public void Set(string s,string k,long v){Set(s,k,""+v);}
public void Delete(string s,string k){if(d.ContainsKey(s))d[s].Remove(k);}public void SetSectionComment(string a,string b){}public V Get(string s,string k){var v=new V();if(d.ContainsKey(s)&&d[s].ContainsKey(k))v.s=d[s][k];return v;}public void GetKeys(string s,List<MyIniKey> l){l.Clear();if(d.ContainsKey(s))foreach(var k in d[s].Keys)l.Add(new MyIniKey{Section=s,Name=k});}public V Get(MyIniKey k){return Get(k.Section,k.Name);}
public void GetSections(List<string> l){l.Clear();l.AddRange(d.Keys);}
public override string ToString(){return string.Join("\n",d.Select(x=>"["+x.Key+"]\n"+string.Join("\n",x.Value.Select(y=>y.Key+"="+y.Value))));}}
public class Base{public static GTS G;public static PB M;public static string St="";public GTS GridTerminalSystem{get{return G;}}public PB Me{get{return M;}}public string Storage{get{return St;}set{St=value;}}public RT Runtime=new RT();public void Echo(string s){}}
class T{static public Dictionary<int,double> K=new Dictionary<int,double>{{2,0.7010},{3,0.8440},{6,0.9660},{20,0.5440},{24,0.1980},{25,0.8420},{28,0.0860},{29,0.8580},{1,1.0720},{5,1.3089},{7,1.1281},{9,1.4618},{10,1.1950},{11,1.3610},{12,1.3885},{13,1.4635},{14,1.4777},{16,0.9717},{17,1.2637},{18,1.4499},{21,1.0269},{22,1.3891},{26,1.3543},{30,1.4325}},Lo=new Dictionary<int,double>{{0,1.4540},{4,1.4549},{8,1.4558},{15,1.5367},{19,1.5379},{23,1.5391},{27,1.5403},{31,1.5415}};
static double[] X={-15,-10,10,15},Z={10,17.5,25,47.5,57.5,67.5,77.5,87.5};
static string Env=Environment.GetEnvironmentVariable("MR");
static void Sim(){}
static void Layout(){var g=Base.G;var old=g.b;g.b=new List<IMyTerminalBlock>();Base.St="";Base.M=new PB();
var c=new IMyShipController{CustomName="Decoy"};var m=new IMyShipController{CustomName="Bridge",IsMainCockpit=true,pos=new Vector3D(-7.5,3,-40)};g.b.Add(c);g.b.Add(m);
double[] z={10,17.5,25,47.5,57.5,67.5,77.5,87.5};var want=new Dictionary<long,string>();var l=new List<IMyMotorSuspension>();int n=1;
for(int a=0;a<8;a++)for(int k=0;k<4;k++){var w=new IMyMotorSuspension{EntityId=n,CustomName="Wheel",Height=-1.5f,pos=new Vector3D(new[]{-15,-10,10,15}[k],0,z[a]-40)};w.p["Speed Limit"]=360;w.Top.pos=w.pos;want[n]=(a+1)+new[]{"LO","LI","RI","RO"}[k];w.CustomData=want[n];n++;l.Add(w);}
l[5].IsFunctional=false;var R=new Random(3);g.b.AddRange(l.OrderBy(q=>R.Next()));
var p=new Program();var ls=Base.M.s.t.Split((char)10).SkipWhile(q=>!q.StartsWith("wheel pos")).Skip(1).Where(q=>q!="").Select(q=>q.Split(' ')[0]).ToList();
A(ls.SequenceEqual(want.Values.Select(q=>q=="2LI"?"2LI!":q)),"32 same-named wheels, shuffled, off-centre main cockpit: all IDs right");Console.WriteLine(string.Join("\n",Base.M.s.t.Split('\n').Take(10)));
g.b=old;Base.St="";Base.M=new PB();}
static void A(bool c,string n){Console.WriteLine((c?"ok   ":"FAIL ")+n);}
static void Run(Program p,int n){for(int i=0;i<n;i++)p.Main("",UpdateType.Update10);}
static List<IMyMotorSuspension> W;
static bool Orig(){return W.Where(x=>!x.gone).All(w=>{int i=(int)w.EntityId-1;return w.Height==-1.5f+i*.01f&&w.Strength==20+i&&w.p["Speed Limit"]==(i==0?10:100);});}
static void Mess(){foreach(var w in W){w.Height=-.3f;w.Strength=5;}}
static void Main(){Base.G=new GTS();Base.M=new PB();W=new List<IMyMotorSuspension>();Layout();Sim();
for(int i=0;i<20;i++){var w=new IMyMotorSuspension{EntityId=i+1,CustomName="W"+i,Height=-1.5f+i*.01f,Strength=20+i};w.p["Speed Limit"]=i==0?10:100;w.pos=new Vector3D(new[]{-5,-2.5,2.5,5}[i%4],0,(i/4)*5-10);w.Top.pos=new Vector3D(w.pos.X,w.Height+.523-(i==10||i==11?0:-.25),w.pos.Z);W.Add(w);Base.G.b.Add(w);}
Base.G.b.Add(new IMyShipController());var t=UpdateType.Terminal;Base.M.CustomData="[crawl]\nloadPerMN=0\nrestoreSeconds=2\nrollingRestoreSeconds=6\ngoSeconds=60\nmaxRaise=0.6";var p=new Program();{var cdm=Base.M.CustomData;A(cdm.Contains("returnSeconds=6")&&cdm.Contains("testSeconds=180")&&cdm.Contains("testSpeedKmh=5")&&!cdm.Contains("restoreSeconds")&&!cdm.Contains("goSeconds"),"migrates old settings");Base.M.CustomData=cdm.Replace("returnSeconds=6","returnSeconds=2");p=new Program();}
A(p.Runtime.UpdateFrequency==UpdateFrequency.None&&Orig(),"boots idle, no changes");
var cc=Base.G.b.OfType<IMyShipController>().First();p.Main("log",t);Run(p,7);cc.m+=1500;var tp=W[5].Top;var op=tp.pos;tp.pos=new Vector3D(op.X,op.Y+.05,op.Z);Run(p,20);p.Main("crawl on",t);Run(p,9);p.Main("crawl off",t);Run(p,14);tp.pos=op;Run(p,2);p.Main("log off",t);
var cd=Base.M.CustomData;A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.None,"log stops, idles, settings intact");A(cd.Contains("mass 251500 (+1500)")&&cd.Contains("2LI  sag")&&cd.Contains("crawl SEEK"),"log has mass, sag, plan");Console.WriteLine(string.Join("\n",cd.Split('\n').Skip(13).Take(12))+"\n...\n"+cd.Substring(cd.IndexOf("CHANGES (")).Substring(0,420));
p.Main("log on",t);for(int i=0;i<30000;i++){tp.pos=new Vector3D(op.X,op.Y+(i/6%2)*.05,op.Z);p.Main("",UpdateType.Update10);}p.Main("log off",t);tp.pos=op;A(Base.M.CustomData.Length<63000&&Base.M.CustomData.Contains("lines dropped"),"83 min log stays under limit: "+Base.M.CustomData.Length);
p.Main("go 20",t);Run(p,30);A(!Orig()||W.Any(w=>w.p["Speed Limit"]==20),"go: crawl running");Run(p,170);cd=Base.M.CustomData;A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.None&&cd.Contains("crawl SEEK")&&cd.Contains("Restored 20 of 20")&&!cd.Contains("MATCH"),"go: ran, restored, wrote log, idle");
Func<float> mr=()=>(float)typeof(Program).GetField("cfgMaxRaise",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(p);
var c0=Base.M.CustomData.Split(new[]{"---"},2,0)[0].Trim();p.Main("go 10 maxRaise=0.8 returnSeconds=4",t);Run(p,40);A(mr()==.8f,"trial maxRaise active in test");Run(p,100);cd=Base.M.CustomData;A(mr()==.6f&&Orig()&&cd.Split(new[]{"---"},2,0)[0].Trim()==c0&&cd.Contains("test only: maxraise=0.8")&&p.Runtime.UpdateFrequency==UpdateFrequency.None,"trial settings gone after test, Custom Data untouched");
p.Main("go maxRaise=0.9",t);Run(p,40);p.Main("go",t);Run(p,40);A(mr()==.6f&&Orig(),"early end also drops trial settings");
p.Main("go maxRaise=0.9",t);Run(p,2);p.Main("go",t);A(mr()==.6f,"cancel before crawl drops them");
p.Main("go bogus=3",t);A(p.Runtime.UpdateFrequency==UpdateFrequency.None&&mr()==.6f,"unknown setting refused");p.Main("go maxRaise=abc",t);A(p.Runtime.UpdateFrequency==UpdateFrequency.None,"bad number refused");
p.Main("go maxRaise=0.9",t);Run(p,40);p=new Program();Run(p,20);A(mr()==.6f&&Orig(),"reload mid-test: normal settings, wheels restored");
p.Main("go",t);Run(p,5);p.Main("go",t);A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.None,"go cancelled before crawl");
p.Main("go",t);Run(p,60);p.Main("go",t);Run(p,40);A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.None,"go cancelled during crawl restores");
p.Main("go",t);Run(p,60);p.Main("crawl off",t);Run(p,40);A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.None,"crawl off during go restores");
p.Main("go",t);Run(p,60);p=new Program();Run(p,20);A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.None,"reload during go restores");
var sv=Base.M.CustomData;Base.M.CustomData=sv.Replace("goSteps=","goSteps=1 1LO -1.2; 2 2RO 5; 3 9ZZ -1");p.Main("go 8",t);Run(p,50);A(W.Count(w=>w.Height!=-1.5f+(w.EntityId-1)*.01f)==2,"steps change only named wheels");Run(p,60);cd=Base.M.CustomData;A(Orig()&&cd.Contains("step 1LO offset -1.20")&&cd.Contains("9ZZ NOT FOUND")&&cd.Contains("goSteps=1 1LO"),"steps logged, clamped, restored");Console.WriteLine(cd.Substring(cd.IndexOf("CHANGES (")));
Base.M.CustomData=sv.Replace("goSteps=","goSteps=junk");p.Main("go",t);A(p.Runtime.UpdateFrequency==UpdateFrequency.None,"bad steps refused");Base.M.CustomData=sv;
cc.speed=2;var c2=Base.M.CustomData;Base.M.CustomData=c2.Replace("returnSeconds=2","returnSeconds=6");Console.WriteLine("return setting 6: "+Base.M.CustomData.Contains("returnSeconds=6"));cc.speed=2;p.Main("crawl on",t);Run(p,30);Mess();p.Main("crawl off",t);var lim=new List<float>();for(int i=0;i<40&&p.Runtime.UpdateFrequency==UpdateFrequency.Update10;i++){Run(p,1);lim.Add(W[1].p["Speed Limit"]);if(i==14)A(!Orig()&&lim[14]==100,"rolling exit: still easing at 2.5 s, speed limit untouched");}
Console.WriteLine("limits "+string.Join(" ",lim.Where((x,i)=>i%6==5).Select(x=>x.ToString("0")))+"  took "+(lim.Count/6.0).ToString("0.0")+" s");Console.WriteLine("detail: originals "+Orig()+" runs "+lim.Count+" rate "+p.Runtime.UpdateFrequency);A(Orig()&&lim.Count>=35&&p.Runtime.UpdateFrequency==UpdateFrequency.None,"rolling exit: originals exact, idle");cc.speed=0;Base.M.CustomData=c2;
p.Main("diag",t);Run(p,3);A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.Update10,"diag live, changes nothing");p.Main("snap",t);p.Main("snap",t);
A(Base.M.CustomData.Split(new[]{"---"},9,0).Length==2&&Base.M.CustomData.Contains("speedLimitKmh=20"),"snap keeps settings, replaces old");
p.Main("crawl on",t);Mess();p.Main("crawl off",t);Run(p,14);A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.Update10,"diag stays live after crawl off");p.Main("diag off",t);A(p.Runtime.UpdateFrequency==UpdateFrequency.None,"diag off idles");
p.Main("crawl off",t);A(Orig(),"off while idle is harmless");
p.Main("Crawl On",t);A(p.Runtime.UpdateFrequency==UpdateFrequency.Update10&&W[1].p["Speed Limit"]==100&&W[0].p["Speed Limit"]==10,"on: active, speed limits left alone");
Mess();p.Main("crawl on",t);p.Main("crawl off",t);Run(p,5);A(!Orig()&&W[1].p["Speed Limit"]==100,"restore is gradual");
p.Main("crawl on",t);Mess();p.Main("crawl off",t);Run(p,14);A(Orig()&&p.Runtime.UpdateFrequency==UpdateFrequency.None,"double on + on mid-restore: originals exact, idle");
p.Main("crawl",t);Mess();p=new Program();A(p.Runtime.UpdateFrequency==UpdateFrequency.Update10,"reload mid-crawl resumes");p.Main("crawl",t);Run(p,3);p=new Program();Run(p,14);A(Orig(),"reload mid-restore still restores");
p.Main("crawl on",t);Mess();W[3].gone=true;p.Main("crawl off",t);Run(p,14);A(Orig(),"destroyed wheel skipped");
p.Main("crawl on",t);W[1].p["Speed Limit"]=55;Run(p,6);p.Main("crawl off",t);Run(p,20);A(W[1].p["Speed Limit"]==55,"driver's speed limit change survives crawl off");W[1].p["Speed Limit"]=100;
{var seats=Base.G.b.OfType<IMyShipController>().ToList();var main=seats.FirstOrDefault(x=>x.IsMainCockpit)??seats[0];var other=new IMyShipController{CustomName="Passenger"};Base.G.b.Add(other);p=new Program();
Func<int> head=()=>(int)typeof(Program).GetField("heading",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(p);
Action<IMyShipController,float,int,double> drive=(c,key,dir,v)=>{c.MoveIndicator=new Vector3{Z=key};main.dir=dir;main.speed=v;Run(p,3);};
p.Main("crawl on",t);drive(main,0,-1,2);bool none=head()==0;drive(main,-1,1,2);drive(main,0,-1,2);bool keptW=head()==1;drive(main,1,1,2);drive(main,0,1,2);bool keptS=head()==-1;
A(none&&keptW&&keptS,"direction follows W/S only, rolling never changes it");
main.IsUnderControl=false;other.IsUnderControl=true;drive(other,-1,1,0);bool seatW=head()==1;drive(other,1,1,0);A(seatW&&head()==-1,"keys read from the seat being driven");
other.IsUnderControl=false;other.MoveIndicator=new Vector3();main.dir=1;main.speed=0;p.Main("crawl off",t);Run(p,20);Base.G.b.Remove(other);p=new Program();}
{var main=Base.G.b.OfType<IMyShipController>().First();main.speed=0;main.MoveIndicator=new Vector3();
var F=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance;
for(int i=0;i<4;i++)W[i].Propulsion=false;p.Main("crawl on",t);Run(p,3);
var list=((System.Collections.IEnumerable)typeof(Program).GetField("wheels",F).GetValue(p)).Cast<object>().ToList();
Func<object,string,object> get=(o,n)=>o.GetType().GetField(n,F).GetValue(o);
var bump=list.Where(o=>!(bool)get(o,"Drive")).ToList();var drv=list.Where(o=>(bool)get(o,"Drive")).ToList();
A(bump.Count==3&&bump.Average(o=>(double)get(o,"Target"))<0.75*drv.Average(o=>(double)get(o,"Target"))&&W.Take(4).All(w=>!w.Propulsion&&w.Power==60),"bumpers take a smaller share, propulsion and power untouched");
p.Main("crawl off",t);Run(p,20);for(int i=0;i<4;i++)W[i].Propulsion=true;
var old=W[0].BlockDefinition;W[0].BlockDefinition=new DefId{SubtypeId="Suspension5x5"};
p.Main("crawl on",t);A(p.Runtime.UpdateFrequency==UpdateFrequency.None&&Orig(),"unmeasured wheel type refused, nothing changed");
var tops=W.Select(w=>w.Top.pos).ToArray();
p.Main("calibrate",t);for(int i=0;i<200;i++)p.Main("",UpdateType.Update10);
A(!Base.M.CustomData.Contains("Suspension5x5+RealWheel=")&&Orig(),"calibrate rejects a wheel that is on the ground, restores it");
Action follow=()=>{foreach(var w in W)w.Top.pos=new Vector3D(w.pos.X,w.pos.Y-(-0.40-w.Height),w.pos.Z);};
p.Main("calibrate",t);for(int i=0;i<200;i++){follow();p.Main("",UpdateType.Update10);}
A(Base.M.CustomData.Contains("Suspension5x5+RealWheel=-0.4000")&&Orig(),"calibrate measures the hanging point and restores the wheel");
p.Main("crawl on",t);A(p.Runtime.UpdateFrequency==UpdateFrequency.Update10,"measured type accepted");p.Main("crawl off",t);Run(p,20);
p.Main("calibrate",t);follow();p.Main("",UpdateType.Update10);p.Main("go",t);p.Main("go",t);Run(p,20);A(Orig(),"go during calibrate puts the lifted wheel back");
{string cd0=Base.M.CustomData;Base.M.CustomData="[crawl]\nreturnSeconds=2";W[1].Propulsion=false;W[2].Power=0;var before=W.Select(w=>w.Height+w.Strength).ToArray();var q=new Program();
A(Base.M.s.t.Contains("3x3: 18, 5x5: 1; 17 drive, 2 bumpers")&&Base.M.s.t.Contains("run calibrate for: 5x5")&&W.Select(w=>w.Height+w.Strength).SequenceEqual(before)&&q.Runtime.UpdateFrequency==UpdateFrequency.None,"compile lists sizes, drivers, bumpers, unmeasured types, changes nothing");
q.Main("wheels",t);A(Base.M.s.t.Contains("Unknown command: wheels"),"wheels command is gone");W[1].Propulsion=true;W[2].Power=60;Base.M.CustomData=cd0;}
W[0].BlockDefinition=old;for(int i=0;i<W.Count;i++)W[i].Top.pos=tops[i];
{var q=new Program();q.Main("crawl on",t);A(Base.M.s.t.Contains("Wheels: 19, no change"),"crawl on: same wheels as at compile");q.Main("crawl off",t);Run(q,60);
var x=W.First(w=>!w.gone);var top=x.Top;x.Top=null;q.Main("crawl on",t);A(Base.M.s.t.Contains("Wheels: had 19, now 18 (1 gone)"),"crawl on: reports a lost wheel without a rescan");q.Main("crawl off",t);Run(q,60);
x.Top=top;q.Main("crawl on",t);A(Base.M.s.t.Contains("Wheels: had 18, now 19 (1 new)"),"crawl on: reports an added wheel without a rescan");q.Main("crawl off",t);Run(q,60);p=new Program();}
{var hs=W.Select(w=>w.Height).ToArray();foreach(var w in W)w.Height=-1.5f;var q=new Program();bool good=true;
foreach(float set in new[]{-1f,-1.2f}){foreach(var w in W)w.Height=set;q.Main("crawl on",t);Run(q,60);good&=W.Any(w=>w.Height!=set);q.Main("crawl off",t);Run(q,60);good&=W.Where(w=>!w.gone).All(w=>w.Height==set);}
A(good,"compiled at -1.5, driver sets -1 then -1.2: each crawl off returns to the driver's height");for(int i=0;i<W.Count;i++)W[i].Height=hs[i];}
{var hs=W.Select(w=>w.Height).ToArray();var q=new Program();foreach(var w in W){w.Height=-0.7f;w.Strength+=3;}q.Main("crawl on",t);bool said=Base.M.s.t.Contains("height -0.70 to -0.70");Run(q,60);bool moved=W.Any(w=>w.Height!=-0.7f);q.Main("crawl off",t);Run(q,60);
A(said&&moved&&W.All(w=>w.Height==-0.7f)&&W.Select((w,i)=>w.gone||w.Strength==23+i).All(b=>b),"settings changed after compile are what crawl off returns to");
for(int i=0;i<W.Count;i++){W[i].Height=hs[i];W[i].Strength-=3;}p=new Program();}
var h0=W.Select(w=>w.Height).ToArray();foreach(var w in W){w.MinH=-0.32f;w.MaxH=0.26f;w.Height=-0.2f;}
p.Main("crawl on",t);float low=0,high=-9;for(int i=0;i<120;i++){p.Main("",UpdateType.Update10);low=Math.Min(low,W.Min(w=>w.Height));high=Math.Max(high,W.Max(w=>w.Height));}
A(low>=-0.3201f&&high<=0.2601f,"small wheels stay inside their own height range");p.Main("crawl off",t);Run(p,20);
for(int i=0;i<W.Count;i++){W[i].MinH=-1.5f;W[i].MaxH=1.3f;W[i].Height=h0[i];}}
p.Main("crawl on",t);foreach(var w in W)w.EntityId+=1000;p=new Program();A(p.Runtime.UpdateFrequency==UpdateFrequency.None,"pasted blueprint goes idle");
Base.M.CustomData="[crawl]\ngroup=nope";p.Main("crawl on",t);A(p.Runtime.UpdateFrequency==UpdateFrequency.None,"missing group stays idle");
{var old="[crawl]\ngroup=\ncontroller=\nspeedLimitKmh=20\nreturnSeconds=6\nbalance=true\nmaxRaise=0.6\ncrestRaise=0.2\nmaxStrength=40\nstrengthRate=4\ntipMargin=2\nloadPerMN=22\nliftStrength=50\nminStrength=8\nlowestDrop=-0.4\ndipRaise=2.2\ndipDrop=-1.6\nsquashLimit=1\nslowestKmh=4\nlowestOffset=-1.5\nmoveRate=0.06\nmaxTilt=20\nhangPoint=-0.523\nlogChange=0.003\ntestSeconds=90\ntestSpeedKmh=5\ngoSteps=";
Func<string,string> C=x=>{Base.M.CustomData=x;Base.St="";new Program();return Base.M.CustomData;};Func<string,string,bool> H=(x,l)=>("\n"+x+"\n").Contains("\n"+l+"\n");
var r=C(old+"\n---\nLOG keep me\nmaxTilt=20");A(H(r,"maxTilt=30")&&H(r,"testSeconds=180")&&H(r,"dipRaise=2.2")&&H(r,"dipDrop=-1.6")&&H(r,"settingsVersion=1"),"recompile updates old defaults");
A(r.EndsWith("\n---\nLOG keep me\nmaxTilt=20")&&r.Split(new[]{"---"},0).Length==2,"recompile keeps the log below the line");A(Base.M.s.t.Contains("Custom Data: maxTilt 30, testSeconds 180"),"screen says what changed");
A(C(r)==r,"second recompile changes nothing");
r=C(old.Replace("dipRaise=2.2","dipRaise=1.5").Replace("dipDrop=-1.6","dipDrop=-0.8"));A(H(r,"dipRaise=2.2")&&H(r,"dipDrop=-1.6"),"old dip defaults updated");
r=C(old.Replace("maxTilt=20","maxTilt=25").Replace("maxRaise=0.6","maxRaise=0.9").Replace("testSeconds=90","testSeconds=45"));A(H(r,"maxTilt=25")&&H(r,"maxRaise=0.9")&&H(r,"testSeconds=45"),"player's own values kept");
r=C(C(old).Replace("maxTilt=30","maxTilt=20"));A(H(r,"maxTilt=20"),"old value set again later is kept");
r=C(C(old).Replace("moveRate=0.06\n",""));A(H(r,"moveRate=0.06"),"one deleted setting comes back");
r=C("");A(old.Split('\n').Skip(1).All(l=>r.Contains("\n"+l.Split('=')[0]+"="))&&H(r,"maxTilt=30")&&H(r,"dipRaise=2.2")&&H(r,"dipDrop=-1.6")&&H(r,"testSeconds=180"),"empty Custom Data gets every setting");
r=C("my own notes");A(r=="my own notes","unreadable Custom Data is left alone");
r=C("[crawl]\nloadPerMN=1.1\nliftStrength=9");A(H(r,"loadPerMN=22")&&H(r,"liftStrength=50"),"v0.10 load values still corrected");}
{// v0.17.0: gyro and steering log, long logs over several blocks
Base.St="";Base.M=new PB();Base.M.CustomData="[crawl]\nloadPerMN=0";p=new Program();var g=new[]{new IMyGyro{EntityId=901},new IMyGyro{EntityId=902}};foreach(var x in g)x.BlockDefinition=new DefId{SubtypeId="LargeBlockGyro"};Base.G.b.AddRange(g);
Func<string> L=()=>{var q=Base.M.CustomData;return q.Substring(q.IndexOf("\nCHANGES"));};Func<string> Hd=()=>{var q=Base.M.CustomData;return q.Substring(q.IndexOf("\nLOG v"));};
p.Main("log on",t);Run(p,12);p.Main("log off",t);A(L().Contains("gyro 2 on override 0\n")&&L().Contains("steer -\n")&&L().Split('\n').Count(x=>x.Contains(" gyro "))==1,"quiet gyros and steering: one line each, no repeats");A(Hd().Contains("GYROS 2\n2 x LargeBlockGyro at 100%"),"log lists the gyros");
p.Main("log on",t);cc.RotationIndicator=new Vector2{X=20};Run(p,1);cc.RotationIndicator=new Vector2();Run(p,5);cc.RollIndicator=1;cc.av=new Vector3D(-.1,0,0);Run(p,6);cc.RollIndicator=0;cc.av=new Vector3D(0,-.1,-.2);Run(p,6);cc.av=new Vector3D();p.Main("log off",t);
A(L().Contains("input nose -100%\n"),"short mouse push is caught, down = nose down");A(L().Contains("input roll +20% turning nose -5.7\n"),"roll key and nose-down turning");A(L().Contains("turning yaw +5.7 roll +11.5\n"),"right turn and right lean are positive");A(Hd().Contains("gyro input 1.2 s, gyro override 0.0 s"),"summary has gyro time");
p.Main("log on",t);g[0].GyroOverride=true;g[0].Pitch=.2f;Run(p,6);g[0].Pitch=0;g[0].Yaw=.1f;g[0].Roll=.1f;Run(p,6);g[0].GyroOverride=false;g[1].IsWorking=false;Run(p,6);p.Main("log off",t);g[1].IsWorking=true;
A(L().Contains("gyro 2 on override 1 target nose -11.5\n")&&L().Contains("override 1 target yaw +5.7 roll +5.7\n"),"override target, signs as the game applies them");A(L().Contains("gyro 1 on override 0\n"),"gyro switched off shows");
var st=W.Where(w=>!w.gone).Take(4).ToList();p.Main("log on",t);cc.MoveIndicator=new Vector3{X=-1};foreach(var w in st)w.Top.WorldMatrix=new MatrixD{Axle=true,A=-20*Math.PI/180};cc.side=-.5;Run(p,6);cc.MoveIndicator=new Vector3{X=1};foreach(var w in st)w.Top.WorldMatrix=new MatrixD{Axle=true,A=(w.pos.X<0?10:200)*Math.PI/180};cc.side=0;Run(p,6);cc.MoveIndicator=new Vector3();p.Main("log off",t);
Console.WriteLine(string.Join("\n",L().Split('\n').Where(x=>x.Contains("steer"))));
A(L().Contains("steer A 1:-20 2L:-10 slide L0.5\n"),"A key, wheels left, sliding left");A(L().Contains("steer D 1L:+10 1R:+20 2L:+5\n"),"D key, sides apart, axle pointing either way reads the same");A(Hd().Contains("steering left 1.0 s, right 1.0 s"),"summary has steering time");
foreach(var w in st){w.Steering=false;}p.Main("log on",t);Run(p,6);p.Main("log off",t);A(L().Contains("steer -\n"),"wheels that don't steer are left out");foreach(var w in st){w.Steering=true;w.Top.WorldMatrix=new MatrixD();}
// long logs: every wheel moves all the time, and each line carries its own time
var tops=W.Where(w=>!w.gone).Select(w=>w.Top).ToList();var ys=tops.Select(x=>x.pos).ToList();Action<int> Busy=n=>{for(int i=0;i<n;i++){for(int k=0;k<tops.Count;k++)tops[k].pos=new Vector3D(ys[k].X,ys[k].Y+(i/6%2)*.05,ys[k].Z);p.Main("",UpdateType.Update10);}for(int k=0;k<tops.Count;k++)tops[k].pos=ys[k];};
Func<string,int> N=x=>x.Split('\n').Count(y=>y.Contains("  sag ")&&char.IsDigit(y[0])&&y.Contains("("));Func<int> Said=()=>int.Parse(Base.M.s.t.Split(new[]{"Log: "},0)[1].Split(' ')[0]);
p.Main("log on",t);Busy(6*600);p.Main("log off",t);var one=L();A(one.Contains("\n0.2 ")||one.Contains("\n0.3 ")||one.Contains("\n1.0 "),"no spare blocks: the start is kept");A(one.Contains("lines dropped before this")&&one.Contains("\n599.")&&Base.M.CustomData.Length<63000,"no spare blocks: the end is kept, gap is marked, size "+Base.M.CustomData.Length);A(Base.M.s.t.Contains("DROPPED"),"screen says lines were dropped");
var bl=new[]{3,1,2,4,5,6,7,8,9}.Select(i=>new IMyTerminalBlock{EntityId=950+i,CustomName="Light [Crawl Log] "+i}).ToList();var mine=new IMyTerminalBlock{EntityId=990,CustomName="LCD [crawl log] 0",CustomData="my notes"};Base.G.b.AddRange(bl);Base.G.b.Add(mine);
p.Main("log on",t);Busy(6*600);p.Main("log off",t);var by=bl.OrderBy(x=>x.CustomName).ToList();var used=by.Where(x=>x.CustomData.StartsWith("CRAWL LOG v")&&x.CustomData.Contains(" part ")).ToList();
var all=L()+string.Join("",used.Select(x=>x.CustomData.Substring(x.CustomData.IndexOf('\n')+1)));int lines=all.Split('\n').Count(x=>x.Length>0&&char.IsDigit(x[0])&&x.IndexOf(' ')>0&&x.Substring(0,x.IndexOf(' ')).Contains("."));
Console.WriteLine("10 min busy log: "+Said()+" lines, "+all.Length+" chars, blocks used "+used.Count);
A(Base.M.s.t.Contains("complete")&&lines==Said(),"spare blocks: 10 min log complete, no line lost: "+lines+" of "+Said());
var tm=all.Split('\n').Where(x=>x.Length>0&&char.IsDigit(x[0])).Select(x=>{double d;return double.TryParse(x.Split(' ')[0],out d)?d:-1;}).Where(d=>d>=0).ToList();A(tm.Zip(tm.Skip(1),(a,b)=>b>=a).All(b=>b),"parts are in order of block name");
A(by.All(x=>x.CustomData.Length<64000)&&Base.M.CustomData.Length<64000,"every part fits the game's 64000 limit");A(mine.CustomData=="my notes"&&Base.M.CustomData.Contains("not used, has its own Custom Data: LCD [crawl log] 0"),"a block with its own Custom Data is not touched");
p.Main("log on",t);Run(p,12);p.Main("log off",t);A(by.All(x=>!x.CustomData.Contains(" part "))&&Base.M.s.t.Contains("complete"),"short log: only this block, old parts cleared");
foreach(var x in by.Skip(1))x.gone=true;p.Main("log on",t);Busy(6*600);p.Main("log off",t);A(by[0].CustomData.Contains("dropped before this")&&L().Contains("part 2 is in: Light")&&by[0].CustomData.Contains("\n599."),"one spare block too small: start and end kept");
foreach(var x in by)x.gone=false;p.Main("log on",t);Busy(600);by[0].gone=true;Busy(6*300);p.Main("log off",t);A(L().Contains("LOST, block gone"),"block destroyed mid log is reported");A(p.Runtime.UpdateFrequency==UpdateFrequency.None,"idle after logging");
Base.G.b.RemoveAll(x=>x is IMyGyro||x.CustomName.ToLower().Contains("[crawl log]"));}
{// v0.18.0: roll assist. Roll angle in degrees, right side down +. Wheels touch or hang per side.
Base.St="";Base.M=new PB();Base.M.CustomData="[crawl]\nloadPerMN=0";Base.G.b.RemoveAll(x=>x is IMyGyro);var gs=new[]{new IMyGyro{EntityId=911,Pitch=.1f,Yaw=.2f,Roll=.3f},new IMyGyro{EntityId=912,Pitch=.1f,Yaw=.2f,Roll=.3f}};Base.G.b.AddRange(gs);
var live=W.Where(w=>!w.gone).ToList();var p0=live.Select(w=>w.pos).ToList();var g0=cc.grav;cc.grav=new Vector3D(0,-9.81,0);
Action<double,double,bool,bool> At=(deg,rate,lt,rt)=>{var m=new MatrixD{Rl=deg*Math.PI/180};cc.WorldMatrix=m;foreach(var x in gs)x.WorldMatrix=m;cc.av=m.Forward*(rate*Math.PI/180);for(int i=0;i<live.Count;i++){var w=live[i];w.pos=m.Right*p0[i].X+m.Forward*-p0[i].Z;w.Top.pos=w.pos+m.Down*(-.523-w.Height-((p0[i].X<0?lt:rt)?.3:0));}};
Func<IMyGyro> Act=()=>gs.FirstOrDefault(x=>x.GyroOverride);Func<bool> Back=()=>gs.All(x=>!x.GyroOverride&&x.Pitch==.1f&&x.Yaw==.2f&&x.Roll==.3f);Action<double,double,bool,bool,int> Go=(d,q,a,b,n)=>{for(int i=0;i<n;i++){At(d,q,a,b);p.Main("",UpdateType.Update10);}};
Func<Program> New=()=>{Base.St="";At(35,0,true,true);var q=new Program();q.Main("crawl on",t);return q;};
p=New();Go(35,0,true,true,12);Go(35,3,true,true,3);A(Act()==null&&Back(),"roll assist: wheels down on both sides, no action");Go(37,3,false,true,2);A(Act()==null,"uphill wheels light, slow and small: no action");
Go(40,8,false,true,1);A(Act()!=null&&Act().Roll<-.08f&&Math.Abs(Act().Pitch)<.001f&&Math.Abs(Act().Yaw)<.001f,"uphill side lifts and it rolls downhill: pushed back at once, roll only");
Go(50,8,false,false,1);A(Act()!=null&&Act().Roll<-.2f,"every wheel off the ground: still pushing back");Go(60,30,false,false,1);A(Act()==null,"fast roll: override off, the game's stronger braking works");Go(70,10,false,false,1);A(Act()!=null,"slower again: override back on");Go(37,-12,false,true,1);A(Act()!=null&&Act().Roll>-.05f,"near the ground: let down gently");
Go(35,0,true,true,3);A(Back(),"both sides down: gyro given back with its own settings");
Go(40,8,false,true,2);bool was=Act()!=null;p.Main("crawl off",t);A(was&&Back(),"crawl off in the middle of a roll gives the gyro back");Go(35,0,true,true,60);
p=New();Go(35,0,true,true,6);Go(40,8,false,true,2);was=Act()!=null;p.Save();p=new Program();A(was&&Back(),"reload in the middle of a roll gives the gyro back");p.Main("crawl off",t);Go(35,0,true,true,60);
p=New();Go(35,0,true,true,6);Go(40,8,false,true,130);A(Back()&&Base.M.s.t.Contains("GAVE UP"),"gives up after 20 s");Go(40,8,false,true,6);A(Back(),"and stays off until both sides have been down");p.Main("crawl off",t);Go(35,0,true,true,60);
p=New();Go(35,0,true,true,6);Go(40,-8,false,true,3);A(Back(),"rolling back to the slope by itself: no action");Go(35,0,true,true,6);Go(40,-8,true,false,3);A(Back(),"tipping uphill, leaning less: no action");Go(35,0,true,true,6);
gs[0].GyroOverride=true;Go(40,8,false,true,3);A(gs[0].GyroOverride&&gs[0].Roll==.3f&&!gs[1].GyroOverride,"a gyro already on override is left alone");gs[0].GyroOverride=false;Go(35,0,true,true,6);
foreach(var x in gs)x.IsWorking=false;Go(40,8,false,true,3);A(Back(),"gyros off: nothing happens");foreach(var x in gs)x.IsWorking=true;p.Main("crawl off",t);Go(35,0,true,true,60);
Base.M.CustomData=Base.M.CustomData.Replace("rollAssist=true","rollAssist=false");p=New();Go(35,0,true,true,6);Go(40,8,false,true,3);A(Back(),"rollAssist=false: off");p.Main("crawl off",t);Go(35,0,true,true,60);
Base.M.CustomData=Base.M.CustomData.Replace("rollAssist=false","rollAssist=true");Go(0,0,true,true,1);p=New();Go(-35,0,true,true,12);Go(-40,-8,true,false,1);A(Act()!=null&&Act().Roll>.08f,"rolling to the left is caught too");Go(-35,0,true,true,3);p.Main("crawl off",t);Go(0,0,true,true,60);
cc.WorldMatrix=new MatrixD();cc.av=new Vector3D();cc.grav=g0;for(int i=0;i<live.Count;i++)live[i].pos=p0[i];Base.G.b.RemoveAll(x=>x is IMyGyro);}
{// v0.19.0: raised ends. 10 sets of 4; the first two and last two are 2x2 and sit higher.
var F=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance;
var keepB=Base.G.b;Base.St="";Base.M=new PB();var R=new List<IMyMotorSuspension>();double[] up={2.5,1.25,0,0,0,0,0,0,1.25,2.5};
for(int a=0;a<10;a++)for(int k=0;k<4;k++){var w=new IMyMotorSuspension{EntityId=2000+a*4+k,CustomName="R",Height=up[a]>0?-0.9f:-1.5f,Strength=20,pos=new Vector3D(new[]{-15,-10,10,15}[k],up[a],a*8+(a>4?9:5))};if(up[a]>0)w.BlockDefinition=new DefId{SubtypeId="OffroadSuspension2x2"};w.p["Speed Limit"]=100;R.Add(w);}
var cab=new IMyShipController{IsMainCockpit=true};Base.G.b=new List<IMyTerminalBlock>();Base.G.b.Add(cab);Base.G.b.AddRange(R);
Action<int[]> Touch=on=>{for(int i=0;i<R.Count;i++){var w=R[i];w.Top.pos=new Vector3D(w.pos.X,w.pos.Y-(-.523-w.Height-(on.Contains(i/4+1)?.3:0)),w.pos.Z);}};
Func<Program,string,object> Q=(q,n)=>typeof(Program).GetField(n,F).GetValue(q);Action<Program,int[],int> Roll2=(q,on,n)=>{for(int i=0;i<n;i++){Touch(on);q.Main("",UpdateType.Update10);}};
int[] lev={3,4,5,6,7,8};Touch(lev);string baseCd="[crawl]\nreturnSeconds=2\n[wheeltypes]\nOffroadSuspension2x2+RealWheel=-0.5230 0\n";
Base.M.CustomData=baseCd;p=new Program();A(Base.M.s.t.Contains("Raised sets: 2 front, 2 back"),"raised ends found from their height");
cab.speed=0;p.Main("crawl on",t);cab.speed=3;cab.MoveIndicator=new Vector3{Z=-1};Roll2(p,lev,30);
A(!(bool)Q(p,"inDip")&&!(bool)Q(p,"few")&&!(bool)Q(p,"crest"),"raised ends hanging on the flat: no dip, no crest");
A(R.Where((w,i)=>up[i/4]>0).All(w=>w.Height==-1.5f),"raised ends are pushed fully down, past their saved height");
A((bool)Q(p,"loadKnown"),"unknown 2x2 in the air: belly detection stays on");
Roll2(p,new[]{4,5,6,7,8},30);A(!(bool)Q(p,"inDip")&&!(bool)Q(p,"crest"),"front light on a climb: not a dip, not a crest");
Roll2(p,new[]{5,6},12);A((bool)Q(p,"crest"),"both level ends hanging is still a crest");Roll2(p,lev,30);
Roll2(p,new[]{1,3,4,5,6,7,8},6);A(!(bool)Q(p,"loadKnown"),"unknown 2x2 touching: belly detection pauses");
Roll2(p,lev,20);R.ForEach(w=>{w.Height=w.pos.Y>0?-1.5f:w.Height;});
Roll2(p,new[]{1,3,4,5,6,7,8},9);A(R.Take(4).All(w=>w.Height>-1.3f&&w.Strength<20)&&R.Skip(36).All(w=>w.Height==-1.5f),"front 2x2 touches, next set hangs: it rises and softens, the back stays down");
Roll2(p,new[]{2,3,4,5,6,7,8},25);float was2=R[4].Height;Roll2(p,new[]{2,3,4,5,6,7,8},3);A(R[4].Height<=was2,"next set is down: the raised end stops giving way");
Roll2(p,lev,40);foreach(var w in R.Take(4))w.Height=0;Roll2(p,lev,12);A(R.Take(4).All(w=>w.Height==-1.5f),"a raised end that loses the ground reaches back down within 2 s");
cab.speed=0;cab.MoveIndicator=new Vector3();p.Main("crawl off",t);Roll2(p,lev,40);A(R.Select((w,i)=>w.Height==(up[i/4]>0?-0.9f:-1.5f)&&w.Strength==20).All(x=>x),"crawl off puts raised ends back to their saved height");
Base.St="";Base.M.CustomData=baseCd.Replace("returnSeconds=2","returnSeconds=2\nraisedStep=0");p=new Program();A(!Base.M.s.t.Contains("Raised sets"),"raisedStep=0 turns it off");
Base.St="";Base.M.CustomData=baseCd;for(int i=0;i<R.Count;i++)R[i].pos=new Vector3D(R[i].pos.X,0,R[i].pos.Z);Touch(lev);p=new Program();A(!Base.M.s.t.Contains("Raised sets"),"level rover: no raised ends");
Base.G.b=keepB;}
}}
