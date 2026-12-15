namespace Utils.InstancedRendering.Basic;

public class InstancedBatch
{
	public const int MaxInstancesInBatch = 584; //Field offset: 0x0
	private static readonly int _instancedColor; //Field offset: 0x0
	private readonly MaterialPropertyBlock _materialPropertyBlock; //Field offset: 0x10
	private readonly List<Matrix4x4> _trs; //Field offset: 0x18
	private readonly List<Vector4> _colors; //Field offset: 0x20
	private Mesh _mesh; //Field offset: 0x28
	private Material _material; //Field offset: 0x30
	private Color _lodDebugColor; //Field offset: 0x38

	public Material Material
	{
		 get { } //Length: 5
	}

	private static InstancedBatch() { }

	public InstancedBatch() { }

	public void AddInstance(Matrix4x4 trs, Vector4 color) { }

	public void Clear() { }

	public void Draw(Camera camera, uint renderingLayerMask, ShadowCastingMode shadowCastingMode, bool isDepthPrePass) { }

	public Material get_Material() { }

	public void SetupData(Mesh mesh, Material material, Color lodDebugColor) { }

}

