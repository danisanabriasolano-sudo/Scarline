using System.Collections; using System.Collections.Generic; using UnityEngine; using UnityEngine.SceneManagement;
namespace Scarline.World {
 public sealed class SectorStreamer:MonoBehaviour {
  [SerializeField] Transform player; [SerializeField] WorldSector[] sectors; [SerializeField] float checkInterval=2f;
  readonly HashSet<string> loaded=new HashSet<string>(),loading=new HashSet<string>(),unloading=new HashSet<string>();
  IEnumerator Start(){while(true){UpdateSectors();yield return new WaitForSeconds(checkInterval);}}
  void UpdateSectors(){if(!player)return; foreach(var sector in sectors){if(!sector||string.IsNullOrWhiteSpace(sector.sceneName))continue; Vector2 p=new Vector2(player.position.x,player.position.z); bool near=Vector2.Distance(p,sector.worldCoordinate)<=sector.activationRadius; string scene=sector.sceneName; if(near&&!loaded.Contains(scene)&&!loading.Contains(scene))StartCoroutine(Load(scene)); else if(!near&&loaded.Contains(scene)&&!unloading.Contains(scene))StartCoroutine(Unload(scene));}}
  IEnumerator Load(string scene){loading.Add(scene);var op=SceneManager.LoadSceneAsync(scene,LoadSceneMode.Additive);if(op!=null){while(!op.isDone)yield return null;loaded.Add(scene);}loading.Remove(scene);}
  IEnumerator Unload(string scene){unloading.Add(scene);loaded.Remove(scene);var op=SceneManager.UnloadSceneAsync(scene);if(op!=null)while(!op.isDone)yield return null;unloading.Remove(scene);}
 }
}
