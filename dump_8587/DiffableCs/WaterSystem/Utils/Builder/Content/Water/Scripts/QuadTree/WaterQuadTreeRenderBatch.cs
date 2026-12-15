namespace Utils.Builder.Content.Water.Scripts.QuadTree;

public class WaterQuadTreeRenderBatch
{
	private const int MaxInstancesInBatch = 1023; //Field offset: 0x0
	private readonly Matrix4x4[] _trs; //Field offset: 0x10
	private readonly MaterialPropertyBlock _materialPropertyBlock; //Field offset: 0x18
	private readonly Mesh _mesh; //Field offset: 0x20
	private readonly Material _waterMaterial; //Field offset: 0x28
	private readonly Material _depthMaterial; //Field offset: 0x30
	private int _count; //Field offset: 0x38

	public WaterQuadTreeRenderBatch(Mesh mesh, Material waterMaterial, Material depthMaterial) { }

	public void Draw(Camera camera) { }

	public bool TryAddInstance(Matrix4x4 trs) { }

}

