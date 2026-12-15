namespace ShinySSRR;

[ExecuteAlways]
public class SkyboxBaker : MonoBehaviour
{
	private const string BAKER_CAM_NAME = "SSR_SkyboxBaker"; //Field offset: 0x0
	public static bool needSkyboxUpdate; //Field offset: 0x0
	private RenderTexture skyboxCubemap; //Field offset: 0x20
	private float lastSkyboxSnapshotTime; //Field offset: 0x28
	private ShinyScreenSpaceRaytracedReflections settings; //Field offset: 0x30
	private Camera cam; //Field offset: 0x38
	private RenderTextureFormat currentSkyboxFormat; //Field offset: 0x40
	private Camera bakerCam; //Field offset: 0x48
	private GameObject bakerGO; //Field offset: 0x50

	private static SkyboxBaker() { }

	public SkyboxBaker() { }

	private void CleanupOrphanedBakerCameras() { }

	private void EnsureBakerCamera() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void ReleaseBakerCamera() { }

	private void ReleaseSkyboxCubemap() { }

	public void UpdateSkyboxCubemap() { }

}

