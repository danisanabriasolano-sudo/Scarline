using UnityEngine;
namespace Scarline.Core {
 public sealed class ScarlineGameManager : MonoBehaviour {
  public static ScarlineGameManager Instance { get; private set; }
  [SerializeField] private Transform player; public Transform Player => player;
  private void Awake() { if (Instance != null && Instance != this) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); }
  public void SetPlayer(Transform value) => player = value;
 }
}
