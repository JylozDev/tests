namespace Utils.SoftwareOcclusionCulling.Debugger;

public class SoftwareOcclusionCullingDebugger : MonoBehaviour
{
	[SerializeField]
	private RawImage _image; //Field offset: 0x20
	[SerializeField]
	private RawImage _imageDownsampled; //Field offset: 0x28
	[SerializeField]
	private bool _debuggingEnabled; //Field offset: 0x30
	private Texture2D _texture; //Field offset: 0x38
	private Texture2D _textureDownsampled; //Field offset: 0x40

	public SoftwareOcclusionCullingDebugger() { }

	public void ManualUpdate(NativeArray<Single> occlusionBuffer, NativeArray<Single> occlusionBufferDownsampled, int occlusionDepthWidth, int occlusionDepthHeight, float2 viewportSize, float cameraNearClipPlane, float cameraFarClipPlane) { }

	private void OnDisable() { }

	private JobHandle ShowTexture(NativeArray<Single> buffer, Texture2D texture2D, float cameraNearClipPlane, float cameraFarClipPlane) { }

}

