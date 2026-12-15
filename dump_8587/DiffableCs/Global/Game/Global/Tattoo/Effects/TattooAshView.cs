namespace Game.Global.Tattoo.Effects;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
[ExecuteAlways]
public sealed class TattooAshView : MonoBehaviour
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
		public GraphicsBuffer UV; //Field offset: 0x68
		public GraphicsBuffer Cdf; //Field offset: 0x70
		public GraphicsBuffer Particles; //Field offset: 0x78
		public GraphicsBuffer Cursor; //Field offset: 0x80
		public GraphicsBuffer FreeSlots; //Field offset: 0x88
		public int VertexCount; //Field offset: 0x90
		public int TriangleCount; //Field offset: 0x94
		public int CandidateCount; //Field offset: 0x98
		public int Seed; //Field offset: 0x9C
		public int TattooHash; //Field offset: 0xA0
		public float PreviousProgress; //Field offset: 0xA4
		public bool Initialized; //Field offset: 0xA8
		public Bounds Bounds; //Field offset: 0xAC
		public readonly MaterialPropertyBlock Properties; //Field offset: 0xC8
		public readonly MaterialPropertyBlock DrawProperties; //Field offset: 0xD0

		public Surface() { }

		public override void Dispose() { }

	}

	private static readonly ProfilerMarker UpdateMarker; //Field offset: 0x0
	private const float _rewindThreshold = 0,05; //Field offset: 0x0
	private const float _lifetimeVariance = 0,35; //Field offset: 0x0
	private const int _flakeVertexCount = 24; //Field offset: 0x0
	private const int _particleStride = 64; //Field offset: 0x0
	private const int _vertexStride = 32; //Field offset: 0x0
	[SerializeField]
	private ComputeShader _simulation; //Field offset: 0x20
	[SerializeField]
	private Material _material; //Field offset: 0x28
	[SerializeField]
	private SkinnedMeshRenderer[] _surfaces; //Field offset: 0x30
	[Header("Emission")]
	[Range(0.1, 20)]
	[SerializeField]
	private float _particlesPerSquareCentimeter; //Field offset: 0x38
	[Range(128, 8192)]
	[SerializeField]
	private int _maxParticlesPerSurface; //Field offset: 0x3C
	[SerializeField]
	private int _seed; //Field offset: 0x40
	[Header("Appearance")]
	[Min(0.1)]
	[SerializeField]
	private float _sizeMillimeters; //Field offset: 0x44
	[Range(0, 0.95)]
	[SerializeField]
	private float _sizeRandomness; //Field offset: 0x48
	[Min(0.1)]
	[SerializeField]
	private float _lifetimeSeconds; //Field offset: 0x4C
	[Header("Motion")]
	[Min(0)]
	[SerializeField]
	private float _outwardSpeedMillimetersPerSecond; //Field offset: 0x50
	[SerializeField]
	private float _riseSpeedMillimetersPerSecond; //Field offset: 0x54
	[Min(0)]
	[SerializeField]
	private float _turbulenceMillimetersPerSecond; //Field offset: 0x58
	[Min(0.01)]
	[SerializeField]
	private float _drag; //Field offset: 0x5C
	[Min(0)]
	[SerializeField]
	private float _rotationDegreesPerSecond; //Field offset: 0x60
	private readonly List<Surface> _states; //Field offset: 0x68
	private bool _initialized; //Field offset: 0x70
	private int _skin; //Field offset: 0x74
	private int _clear; //Field offset: 0x78
	private int _clearCursor; //Field offset: 0x7C
	private int _emit; //Field offset: 0x80
	private int _simulate; //Field offset: 0x84
	private int _settingsHash; //Field offset: 0x88
	private double _lastTime; //Field offset: 0x90

	private static TattooAshView() { }

	public TattooAshView() { }

	private void Bind(Surface state) { }

	private static GraphicsBuffer Buffer(T[] data) { }

	private static void DestroyResource(object resource) { }

	public void Evaluate(double time) { }

	private void EvaluateFrame(double time) { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static float ReadFloat(Surface state, Material material, int property) { }

	private static Texture ReadTexture(Surface state, Material material, int property) { }

	public void Release() { }

	private void Render(ScriptableRenderContext context, Camera camera) { }

	private void SetMotion(ComputeShader program, float elapsed, float time) { }

	private void Skin(Surface state) { }

	private bool TryCreateSurface(SkinnedMeshRenderer renderer, int seed, out Surface state) { }

	private bool TryInitialize() { }

}

