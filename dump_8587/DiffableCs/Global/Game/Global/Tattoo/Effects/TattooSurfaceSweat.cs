namespace Game.Global.Tattoo.Effects;

[DisallowMultipleComponent]
[ExecuteAlways]
public sealed class TattooSurfaceSweat : MonoBehaviour
{
	private sealed class Surface : IDisposable
	{
		public SkinnedMeshRenderer Renderer; //Field offset: 0x10
		public Mesh Source; //Field offset: 0x18
		public ComputeShader Program; //Field offset: 0x20
		public Transform[] Bones; //Field offset: 0x28
		public Matrix4x4[] Bindposes; //Field offset: 0x30
		public Matrix4x4[] Matrices; //Field offset: 0x38
		public GraphicsBuffer Rest; //Field offset: 0x40
		public GraphicsBuffer Weights; //Field offset: 0x48
		public GraphicsBuffer BoneMatrices; //Field offset: 0x50
		public GraphicsBuffer Vertices; //Field offset: 0x58
		public GraphicsBuffer Triangles; //Field offset: 0x60
		public GraphicsBuffer Neighbors; //Field offset: 0x68
		public GraphicsBuffer UV; //Field offset: 0x70
		public GraphicsBuffer Areas; //Field offset: 0x78
		public GraphicsBuffer Cdf; //Field offset: 0x80
		public GraphicsBuffer Blocks; //Field offset: 0x88
		public GraphicsBuffer Drops; //Field offset: 0x90
		public GraphicsBuffer RenderDrops; //Field offset: 0x98
		public GraphicsBuffer Bins; //Field offset: 0xA0
		public RenderTexture Trail; //Field offset: 0xA8
		public GraphicsBuffer TrailStamp; //Field offset: 0xB0
		public int VertexCount; //Field offset: 0xB8
		public int TriangleCount; //Field offset: 0xBC
		public int Count; //Field offset: 0xC0
		public int Words; //Field offset: 0xC4
		public int Resolution; //Field offset: 0xC8
		public int Seed; //Field offset: 0xCC
		public Vector3 GridMin; //Field offset: 0xD0
		public Vector3 GridScale; //Field offset: 0xDC
		public bool Initialized; //Field offset: 0xE8
		public readonly MaterialPropertyBlock Block; //Field offset: 0xF0

		public Surface() { }

		public override void Dispose() { }

	}

	private static readonly ProfilerMarker UpdateMarker; //Field offset: 0x0
	private const int _vertexStride = 32; //Field offset: 0x0
	private const int _dropStride = 48; //Field offset: 0x0
	private const int _maxTrailResolution = 2048; //Field offset: 0x0
	private const int _minTrailResolution = 256; //Field offset: 0x0
	private const int _scanGroupSize = 256; //Field offset: 0x0
	private const int _renderDropStride = 48; //Field offset: 0x0
	private const float _influenceRadii = 8; //Field offset: 0x0
	private const int _gridCells = 32768; //Field offset: 0x0
	private const int _gridSize = 32; //Field offset: 0x0
	private const int _depthResolution = 128; //Field offset: 0x0
	private static GraphicsBuffer _fallbackDrops; //Field offset: 0x8
	private static GraphicsBuffer _fallbackBins; //Field offset: 0x10
	[SerializeField]
	private ComputeShader _simulation; //Field offset: 0x20
	[SerializeField]
	private SkinnedMeshRenderer[] _surfaces; //Field offset: 0x28
	[SerializeField]
	private Camera _focusCamera; //Field offset: 0x30
	[Range(0, 1)]
	[SerializeField]
	private float _cameraPreference; //Field offset: 0x38
	[Range(0, 0.5)]
	[SerializeField]
	private float _cameraMargin; //Field offset: 0x3C
	[Min(0.5)]
	[SerializeField]
	private float _offscreenGraceSeconds; //Field offset: 0x40
	[Range(1, 1024)]
	[SerializeField]
	private int _dropsPerSquareMeter; //Field offset: 0x44
	[Range(32, 512)]
	[SerializeField]
	private int _maxDropsPerSurface; //Field offset: 0x48
	[Min(0.1)]
	[SerializeField]
	private float _radiusMillimeters; //Field offset: 0x4C
	[Range(0, 0.9)]
	[SerializeField]
	private float _sizeRandomness; //Field offset: 0x50
	[Min(0)]
	[SerializeField]
	private float _speedMillimetersPerSecond; //Field offset: 0x54
	[Range(0, 1)]
	[SerializeField]
	private float _speedRandomness; //Field offset: 0x58
	[Range(0, 1)]
	[SerializeField]
	private float _wandering; //Field offset: 0x5C
	[Min(0)]
	[SerializeField]
	private float _tailMillimeters; //Field offset: 0x60
	[Min(1)]
	[SerializeField]
	private float _lifetimeSeconds; //Field offset: 0x64
	[SerializeField]
	private int _seed; //Field offset: 0x68
	[Range(256, 2048)]
	[SerializeField]
	private int _trailResolution; //Field offset: 0x6C
	[Range(0.2, 5)]
	[SerializeField]
	private float _trailWidthMillimeters; //Field offset: 0x70
	[Min(0.1)]
	[SerializeField]
	private float _trailDrySeconds; //Field offset: 0x74
	[Range(0, 1)]
	[SerializeField]
	private float _trailStrength; //Field offset: 0x78
	private readonly List<Surface> _states; //Field offset: 0x80
	private GraphicsBuffer _depth; //Field offset: 0x88
	private int _settingsHash; //Field offset: 0x90
	private double _lastTime; //Field offset: 0x98
	private double _nextVisibility; //Field offset: 0xA0
	private int _skin; //Field offset: 0xA8
	private int _clearDepth; //Field offset: 0xAC
	private int _raster; //Field offset: 0xB0
	private int _weights; //Field offset: 0xB4
	private int _scan; //Field offset: 0xB8
	private int _scanBlocks; //Field offset: 0xBC
	private int _addOffsets; //Field offset: 0xC0
	private int _clearBins; //Field offset: 0xC4
	private int _simulate; //Field offset: 0xC8
	private int _clearTrail; //Field offset: 0xCC
	private int _resolveTrail; //Field offset: 0xD0

	private static TattooSurfaceSweat() { }

	public TattooSurfaceSweat() { }

	private void Bind(Surface state) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void BindFallbackBuffers() { }

	private static GraphicsBuffer Buffer(T[] data) { }

	private static Vector3Int[] BuildNeighbors(Vector3[] vertices, Vector3Int[] triangles) { }

	private static RenderTexture CreateTexture(int resolution, GraphicsFormat format, string name, FilterMode filter) { }

	private static void DestroyResource(object resource) { }

	public void Evaluate(double time) { }

	private void EvaluateFrame(double time) { }

	private void LateUpdate() { }

	private void OnDisable() { }

	public void Release() { }

	private void SetCamera(ComputeShader program) { }

	private void SetMotion(ComputeShader program, float elapsed) { }

	private void Simulate(Surface state, bool reset) { }

	private void Skin(Surface state) { }

	private bool TryCreateSurface(SkinnedMeshRenderer renderer, int seed, out Surface state) { }

	private bool TryInitialize() { }

}

