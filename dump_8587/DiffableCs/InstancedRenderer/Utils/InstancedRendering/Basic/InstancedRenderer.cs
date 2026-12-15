namespace Utils.InstancedRendering.Basic;

public class InstancedRenderer : InstancedRendererBase
{
	private readonly InstancedRendererData[] _instancedRendererDataPerPrototype; //Field offset: 0x120
	private readonly Material[][] _depthPrePassMaterialsPerPrototype; //Field offset: 0x128
	private readonly List<InstancedBatch> _depthPrePassInstancedBatches; //Field offset: 0x130
	private readonly List<InstancedBatch> _instancedBatches; //Field offset: 0x138
	private readonly List<InstancedBatch> _shadowInstancedBatches; //Field offset: 0x140
	private readonly bool _isDebugLodsEnabled; //Field offset: 0x148

	public InstancedRenderer(List<InstancedPrototype> instancedPrototypes, InstancedRendererData[] instancedRendererDataPerPrototype, List<OrientedBoundingRect> dynamicCullingRects, bool isLodCrossFadeEnabled, bool isShadowsEnabled, bool isDebugLodsEnabled, float visibleDistanceFactor, float distanceForLodCalculations, uint renderingLayerMask, bool sortInstancesFrontToBack, Shader depthPrePassShader) { }

	protected virtual void ConfigureSortFrontToBackJob(int prototypeIndex, bool isShadowPass, ref SortFrontToBackJob sortFrontToBackJob) { }

	protected virtual void ConfigureWriteInstancesJob(int prototypeIndex, bool sortInstancesFrontToBack, bool isShadowPass, ref WriteInstancesJob writeInstancesJob) { }

	private Material[][] CreateDepthPrePassMaterials(Shader depthPrePassShader) { }

	public virtual void Dispose() { }

	protected virtual void Draw() { }

	private void DrawBatches(List<InstancedBatch> batches, ShadowCastingMode shadowCastingMode, bool isDepthPrePass) { }

	public virtual void DrawGizmos() { }

	protected virtual ReadOnly<Single> GetLodSwitchOffsetFactorsPerPrototype(int prototypeIndex) { }

	public virtual Material[] GetMaterials() { }

	protected virtual ReadOnly<float4> GetPositionsAndScalesPerPrototype(int prototypeIndex) { }

	private int PrepareBatches(List<InstancedBatch> batches, NativeArray<Instance>[] visibleInstancesPerPrototype, NativeArray<Int32>[] lodStartsPerPrototype, NativeArray<Int32>[] lodCountsPerPrototype, Material[][] depthPrePassMaterialsPerPrototype = null) { }

}

