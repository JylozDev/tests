namespace Utils.Wires;

public class WireAnimationController : IDisposable
{
	private readonly WireAnimationSettings _settings; //Field offset: 0x10
	private readonly List<MeshRenderer> _meshRenderers; //Field offset: 0x18
	private readonly Material _materialInstance; //Field offset: 0x20
	private MaterialPropertyBlock _propertyBlock; //Field offset: 0x28

	public WireAnimationController(Material material, WireAnimationSettings settings, List<MeshRenderer> meshRenderers) { }

	private void BeginCameraRender(ScriptableRenderContext context, Camera currentCamera) { }

	public override void Dispose() { }

	public void ManualUpdate() { }

}

