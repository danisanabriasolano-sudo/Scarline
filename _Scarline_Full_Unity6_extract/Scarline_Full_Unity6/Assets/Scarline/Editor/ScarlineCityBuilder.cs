#if UNITY_EDITOR
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.SceneManagement; using Scarline.Vehicles; using Scarline.CameraSystem; using Scarline.Traffic; using Scarline.Police; using Scarline.UI;
namespace Scarline.EditorTools {
 public static class ScarlineCityBuilder {
  const string ScenePath="Assets/Scarline/Scenes/Scarline_FirstCity.unity";
  [MenuItem("Tools/Scarline/Build First City Prototype")]
  public static void Build(){
   if(!AssetDatabase.IsValidFolder("Assets/Scarline/Scenes"))AssetDatabase.CreateFolder("Assets/Scarline","Scenes");
   Scene scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
   Material ground=Mat(new Color(.17f,.21f,.19f)),road=Mat(new Color(.065f,.07f,.08f)),walk=Mat(new Color(.42f,.43f,.41f)),fac1=Mat(new Color(.36f,.42f,.48f)),fac2=Mat(new Color(.55f,.46f,.36f)),glass=Mat(new Color(.08f,.18f,.24f)),green=Mat(new Color(.12f,.29f,.13f)),red=Mat(new Color(.8f,.055f,.035f)),blue=Mat(new Color(.08f,.27f,.75f)),police=Mat(new Color(.035f,.055f,.09f));
   Cube("City Ground",new Vector3(0,-.65f,0),new Vector3(540,1,540),ground,true);
   for(int i=-2;i<=2;i++){float p=i*90;Cube("North South Avenue",new Vector3(p,0,0),new Vector3(18,.12f,520),road,true);Cube("East West Avenue",new Vector3(0,0,p),new Vector3(520,.12f,18),road,true);Cube("NS Walk L",new Vector3(p-11,.12f,0),new Vector3(3,.25f,520),walk,true);Cube("NS Walk R",new Vector3(p+11,.12f,0),new Vector3(3,.25f,520),walk,true);Cube("EW Walk L",new Vector3(0,.12f,p-11),new Vector3(520,.25f,3),walk,true);Cube("EW Walk R",new Vector3(0,.12f,p+11),new Vector3(520,.25f,3),walk,true);}
   for(int x=-2;x<2;x++)for(int z=-2;z<2;z++){float cx=(x+.5f)*90,cz=(z+.5f)*90;Cube("Park",new Vector3(cx,.18f,cz),new Vector3(27,.25f,27),green,true);for(int b=0;b<4;b++){float ox=(b%2==0?-1:1)*23,oz=(b<2?-1:1)*23;float h=14+((Mathf.Abs(x*13+z*7+b*5)%4)*7);Cube("Building",new Vector3(cx+ox,h/2f,cz+oz),new Vector3(19,h,19),b%2==0?fac1:fac2,true);Cube("Window Strip",new Vector3(cx+ox,h*.62f,cz+oz+9.56f),new Vector3(14,2,.12f),glass,false);}}
   Cube("Ring Highway North",new Vector3(0,.1f,250),new Vector3(540,.2f,24),road,true);Cube("Ring Highway South",new Vector3(0,.1f,-250),new Vector3(540,.2f,24),road,true);Cube("Ring Highway East",new Vector3(250,.1f,0),new Vector3(24,.2f,540),road,true);Cube("Ring Highway West",new Vector3(-250,.1f,0),new Vector3(24,.2f,540),road,true);
   GameObject player=Car("Player Car",new Vector3(0,1,-34),red);Rigidbody rb=player.AddComponent<Rigidbody>();rb.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;player.AddComponent<VehicleController>();
   GameObject cameraGO=new GameObject("Gameplay Camera");Camera cam=cameraGO.AddComponent<Camera>();cam.fieldOfView=68;cameraGO.tag="MainCamera";cameraGO.AddComponent<AudioListener>();FollowCamera follow=cameraGO.AddComponent<FollowCamera>();follow.target=player.transform;cameraGO.transform.position=player.transform.position+new Vector3(0,5,-9);
   GameObject hud=new GameObject("Speedometer HUD");hud.AddComponent<Speedometer>().targetBody=rb;
   Transform[] route=new Transform[8];Vector3[] pts={new Vector3(-175,.8f,-42),new Vector3(-55,.8f,-42),new Vector3(55,.8f,-42),new Vector3(175,.8f,-42),new Vector3(175,.8f,42),new Vector3(55,.8f,42),new Vector3(-55,.8f,42),new Vector3(-175,.8f,42)};
   for(int i=0;i<8;i++){GameObject w=new GameObject("Traffic Route Node "+i);w.transform.position=pts[i];route[i]=w.transform;}
   for(int i=0;i<8;i++){Vector3 pos=pts[(i*2)%8]+new Vector3(0,0,i%2==0?3:-3);GameObject t=Car("Traffic Vehicle "+(i+1),pos,blue);TrafficCar ai=t.AddComponent<TrafficCar>();ai.route=route;ai.speed=8f+(i%3)*1.6f;}
   GameObject pd=new GameObject("Police Pursuit Director");PolicePursuitDirector director=pd.AddComponent<PolicePursuitDirector>();GameObject cop=Car("Police Interceptor",new Vector3(-28,1,-60),police);PoliceChaser chaser=cop.AddComponent<PoliceChaser>();chaser.target=player.transform;chaser.director=director;
   GameObject sun=new GameObject("Sun");Light l=sun.AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.2f;sun.transform.rotation=Quaternion.Euler(48,-32,0);RenderSettings.ambientLight=new Color(.52f,.56f,.62f);RenderSettings.fog=true;RenderSettings.fogColor=new Color(.62f,.69f,.75f);RenderSettings.fogDensity=.0015f;
   EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();Debug.Log("SCARLINE: ciudad creada. Pulsa Play para conducir.");
  }
  static GameObject Car(string name,Vector3 pos,Material bodyMat){GameObject root=new GameObject(name);root.transform.position=pos;GameObject body=Cube("Body",new Vector3(0,.55f,0),new Vector3(2.1f,.75f,4.2f),bodyMat,true);body.transform.SetParent(root.transform,false);GameObject cabin=Cube("Cabin",new Vector3(0,1.12f,-.15f),new Vector3(1.55f,.65f,1.9f),Mat(new Color(.08f,.14f,.18f)),false);cabin.transform.SetParent(root.transform,false);for(int s=-1;s<=1;s+=2)for(int a=-1;a<=1;a+=2){GameObject w=GameObject.CreatePrimitive(PrimitiveType.Cylinder);w.name="Wheel";w.transform.SetParent(root.transform,false);w.transform.localPosition=new Vector3(s*1.08f,.32f,a*1.35f);w.transform.localRotation=Quaternion.Euler(0,0,90);w.transform.localScale=new Vector3(.38f,.18f,.38f);w.GetComponent<Renderer>().sharedMaterial=Mat(Color.black);}return root;}
  static GameObject Cube(string n,Vector3 p,Vector3 s,Material m,bool collider){GameObject g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.position=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=m;if(!collider)Object.DestroyImmediate(g.GetComponent<Collider>());return g;}
  static Material Mat(Color c){Shader sh=Shader.Find("Universal Render Pipeline/Lit");if(sh==null)sh=Shader.Find("Standard");Material m=new Material(sh);m.color=c;return m;}
 }
}
#endif
