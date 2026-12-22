#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Scarline.Editor
{
  public static class ScarlineKenneyVehicleImport
  {
    public const string HeroRealisticGlb = ScarlineAssetImport.HeroGlbPath;
    public const string PoliceGlb = ScarlineKenneyGlbImport.CarRoot + "/police.glb";
    public const string SedanGlb = ScarlineKenneyGlbImport.CarRoot + "/sedan.glb";
    public const string SedanSportsGlb = ScarlineKenneyGlbImport.CarRoot + "/sedan-sports.glb";
    public const string TaxiGlb = ScarlineKenneyGlbImport.CarRoot + "/taxi.glb";
    public const string SuvGlb = ScarlineKenneyGlbImport.CarRoot + "/suv.glb";

    static readonly string[] TrafficPool =
    {
      SedanGlb, SuvGlb, TaxiGlb, SedanSportsGlb, ScarlineKenneyGlbImport.CarRoot + "/hatchback-sports.glb",
      ScarlineKenneyGlbImport.CarRoot + "/van.glb"
    };

    public static bool HasTrafficMeshes => LoadGlb(SedanGlb);

    public static GameObject LoadHero() => ScarlineAssetImport.LoadHeroPrefab();

    public static GameObject LoadPolice() => LoadGlb(PoliceGlb);

    public static GameObject LoadTraffic(int seed) => LoadGlb(TrafficPool[Mathf.Abs(seed) % TrafficPool.Length]);

    public static GameObject LoadGlb(string path) => ScarlineKenneyGlbImport.LoadGlb(path);

    public static GameObject InstantiateTraffic(Transform parent, string name, Vector3 pos, Material bodyMat,
      Material cabinMat, int seed, float yawDegrees, float scale = 2.35f)
    {
      var asset = LoadTraffic(seed);
      if (!asset) return null;

      var root = new GameObject(name);
      root.transform.SetParent(parent, false);
      root.transform.position = pos;
      root.transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);

      var body = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
      body.name = "Body";
      body.transform.localScale = Vector3.one * scale;
      Scarline.ScarlineTrafficMaterialFix.ApplyTrafficCar(root, bodyMat, cabinMat);
      StripPhysics(body);
      return root;
    }

    public static GameObject InstantiatePolice(Transform parent, string name, Vector3 pos, Material bodyMat,
      Material cabinMat, float yawDegrees)
    {
      var asset = LoadPolice();
      if (!asset) return ScarlineKenneyVehicleImport.InstantiateTraffic(parent, name, pos, bodyMat, cabinMat, 99,
        yawDegrees);

      var root = new GameObject(name);
      root.transform.SetParent(parent, false);
      root.transform.position = pos;
      root.transform.rotation = Quaternion.Euler(0f, yawDegrees, 0f);
      var body = (GameObject)PrefabUtility.InstantiatePrefab(asset, root.transform);
      body.name = "Body";
      body.transform.localScale = Vector3.one * 2.4f;
      Scarline.ScarlineTrafficMaterialFix.ApplyTrafficCar(root, bodyMat, cabinMat);
      StripPhysics(body);
      return root;
    }

    static void StripPhysics(GameObject body)
    {
      foreach (var rb in body.GetComponentsInChildren<Rigidbody>(true))
        Object.DestroyImmediate(rb);
      foreach (var col in body.GetComponentsInChildren<Collider>(true))
        Object.DestroyImmediate(col);
    }
  }
}
#endif