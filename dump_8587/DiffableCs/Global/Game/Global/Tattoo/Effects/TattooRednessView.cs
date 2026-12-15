namespace Game.Global.Tattoo.Effects;

[DefaultExecutionOrder(110)]
[DisallowMultipleComponent]
[ExecuteAlways]
public sealed class TattooRednessView : MonoBehaviour
{
	private sealed class Surface : IDisposable
	{
		public SkinnedMeshRenderer Renderer; //Field offset: 0x10
		public Mesh Source; //Field offset: 0x18
		public ComputeShader Program; //Field offset: 0x20
		public RenderTexture Position; //Field offset: 0x28
		public RenderTexture Normal; //Field offset: 0x30
		public RenderTexture UV; //Field offset: 0x38
		public RenderTexture State; //Field offset: 0x40
		public RenderTexture Redness; //Field offset: 0x48
		public RenderTexture Padded; //Field offset: 0x50
		public GraphicsBuffer Heads; //Field offset: 0x58
		public GraphicsBuffer Next; //Field offset: 0x60
		public GraphicsBuffer Activity; //Field offset: 0x68
		public readonly MaterialPropertyBlock Properties; //Field offset: 0x70
		public float PreviousProgress; //Field offset: 0x78
		public int TattooHash; //Field offset: 0x7C
		public int Resolution; //Field offset: 0x80
		public bool Initialized; //Field offset: 0x84

		public Surface() { }

		public override void Dispose() { }

	}

	private static readonly ProfilerMarker UpdateMarker; //Field offset: 0x0
	private const float _rewindThreshold = 0,05; //Field offset: 0x0
	private const int _hashBuckets = 262144; //Field offset: 0x0
	private const float _minRiseSeconds = 0,01; //Field offset: 0x0
	private const float _minFadeSeconds = 0,1; //Field offset: 0x0
	private const int _minResolution = 256; //Field offset: 0x0
	private const int _maxResolution = 1024; //Field offset: 0x0
	[SerializeField]
	private ComputeShader _simulation; //Field offset: 0x20
	[SerializeField]
	private SkinnedMeshRenderer[] _surfaces; //Field offset: 0x28
	[Header("Appearance")]
	[SerializeField]
	private Color _tint; //Field offset: 0x30
	[Range(0, 1)]
	[SerializeField]
	private float _strength; //Field offset: 0x40
	[Range(1, 15)]
	[SerializeField]
	private float _haloWidthMillimeters; //Field offset: 0x44
	[Range(0, 1)]
	[SerializeField]
	private float _variation; //Field offset: 0x48
	[Header("Timing")]
	[Min(0.01)]
	[SerializeField]
	private float _riseSeconds; //Field offset: 0x4C
	[Min(0.1)]
	[SerializeField]
	private float _fadeSeconds; //Field offset: 0x50
	[Header("Quality")]
	[Range(256, 1024)]
	[SerializeField]
	private int _resolution; //Field offset: 0x54
	private readonly List<Surface> _states; //Field offset: 0x58
	private bool _initialized; //Field offset: 0x60
	private int _clearAtlas; //Field offset: 0x64
	private int _raster; //Field offset: 0x68
	private int _clearGrid; //Field offset: 0x6C
	private int _buildGrid; //Field offset: 0x70
	private int _clearState; //Field offset: 0x74
	private int _advance; //Field offset: 0x78
	private int _spread; //Field offset: 0x7C
	private int _pad; //Field offset: 0x80
	private int _settingsHash; //Field offset: 0x84
	private double _lastTime; //Field offset: 0x88

	private static TattooRednessView() { }

	public TattooRednessView() { }

	private void Bind(Surface state) { }

	private static void DestroyResource(object resource) { }

	public void Evaluate(double time) { }

	private void EvaluateFrame(double time) { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private static float ReadFloat(Surface state, Material material, int property) { }

	private static Texture ReadTexture(Surface state, Material material, int property) { }

	public void Release() { }

	private static RenderTexture Texture(int resolution, GraphicsFormat format, string name) { }

	private bool TryCreateSurface(SkinnedMeshRenderer renderer, out Surface state) { }

	private bool TryInitialize() { }

}

