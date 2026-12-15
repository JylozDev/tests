namespace Utils.InstancedRendering.Indirect;

public class InstancedIndirectBatch
{
	private static readonly int _instanceDrawDataBuffer; //Field offset: 0x0
	private const string _lodFadeCrossFadeKeyword = "LOD_FADE_CROSSFADE"; //Field offset: 0x0
	private static readonly int _propertiesBuffer; //Field offset: 0x4
	private static readonly int _instancesOffset; //Field offset: 0x8
	private readonly bool _isShadowsEnabled; //Field offset: 0x10
	private readonly int _lodCount; //Field offset: 0x14
	private readonly Mesh[] _meshes; //Field offset: 0x18
	private readonly Material[] _materials; //Field offset: 0x20
	private readonly Material[] _depthPrePassMaterials; //Field offset: 0x28
	private readonly Material[] _shadowMaterials; //Field offset: 0x30
	private readonly IndirectDrawIndexedArgs[][] _argsArray; //Field offset: 0x38
	private readonly GraphicsBuffer _instancedMeshPropertiesBuffer; //Field offset: 0x40
	private readonly GraphicsBuffer _visibleInstancesBuffer; //Field offset: 0x48
	private readonly GraphicsBuffer _shadowVisibleInstancesBuffer; //Field offset: 0x50
	private NativeArray<InstanceDrawData> _drawData; //Field offset: 0x58
	private NativeArray<InstanceDrawData> _shadowDrawData; //Field offset: 0x68
	private readonly Bounds[] _boundsPerLod; //Field offset: 0x78
	private readonly GraphicsBuffer[] _argsBuffers; //Field offset: 0x80
	private readonly GraphicsBuffer[] _shadowArgsBuffers; //Field offset: 0x88
	public readonly int PrototypeId; //Field offset: 0x90

	public Material[] Materials
	{
		 get { } //Length: 5
	}

	private static InstancedIndirectBatch() { }

	public InstancedIndirectBatch(InstancedPrototype instancedPrototype, NativeArray<InstancedMeshProperties> instancedMeshProperties, int maxInstancesVisibleInRuntime, int prototypeId, bool isLodCrossFadeEnabled, bool isShadowsEnabled, bool isDebugLodsEnabled, Shader depthPrePassShader) { }

	public void ConfigureSortFrontToBackJob(bool isShadowPass, ref SortFrontToBackJob sortFrontToBackJob) { }

	public void ConfigureWriteInstancesJob(bool sortInstancesFrontToBack, bool isShadowPass, ref WriteInstancesJob writeInstancesJob) { }

	public void Dispose(JobHandle jobHandle) { }

	public int Draw(Camera camera, NativeArray<Instance> _, NativeArray<Int32> lodStarts, NativeArray<Int32> lodCounts, NativeArray<Bounds> lodBounds, uint renderingLayerMask, ShadowCastingMode shadowCastingMode, bool isShadowPass) { }

	public void DrawGizmos() { }

	private void DrawLod(Camera camera, int lodIndex, Material material, GraphicsBuffer visibleInstancesBuffer, GraphicsBuffer argsBuffer, Bounds worldBounds, int lodStart, uint renderingLayerMask, ShadowCastingMode shadowCastingMode, int renderQueue) { }

	public Material[] get_Materials() { }

	private static int GetLodInstancesCount(int lodStart, int lodInstancesCount, NativeArray<InstanceDrawData> drawData) { }

	private static void SetLodCrossFadeKeyword(Material material, bool isEnabled) { }

}

