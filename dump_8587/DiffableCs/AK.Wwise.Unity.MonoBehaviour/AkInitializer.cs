//Type is in global namespace

[AddComponentMenu("Wwise/AkInitializer")]
[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
[ExecuteAlways]
public class AkInitializer : MonoBehaviour
{
	private static AkInitializer ms_Instance; //Field offset: 0x0
	public static GeometryData CubeGeometryData; //Field offset: 0x8
	public static GeometryData SphereGeometryData; //Field offset: 0x30
	public AkWwiseAddressablesInitializationSettings InitializationSettings; //Field offset: 0x20

	public AkInitializer() { }

	private void Awake() { }

	private void CreateRoomGeometryData() { }

	public static GameObject GetAkInitializerGameObject() { }

	public void InitializeInitializationSettings() { }

	private bool IsInstance() { }

	private void LateUpdate() { }

	private void OnApplicationFocus(bool focus) { }

	private void OnApplicationPause(bool pauseStatus) { }

	private void OnApplicationQuit() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

