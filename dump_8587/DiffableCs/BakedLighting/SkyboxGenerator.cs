//Type is in global namespace

[RequireComponent(typeof(Camera))]
public class SkyboxGenerator : MonoBehaviour
{
	internal enum SkyboxResolution : int
	{
		Res128 = 128,
		Res256 = 256,
		Res512 = 512,
		Res1024 = 1024,
		Res2048 = 2048,
		Res4096 = 4096,
	}

	[Header("Resolution & Quality")]
	public SkyboxResolution resolution; //Field offset: 0x20
	public bool useHDR; //Field offset: 0x24
	[Header("Camera Settings")]
	public CameraClearFlags clearFlags; //Field offset: 0x28
	public Color backgroundColor; //Field offset: 0x2C
	[Header("Transform & Scene")]
	public bool flipFacesY; //Field offset: 0x3C
	public bool forceLOD0; //Field offset: 0x3D

	public SkyboxGenerator() { }

	private void SetLODOverride(bool enabled) { }

	private void SetupCamera(Camera cam) { }

}

