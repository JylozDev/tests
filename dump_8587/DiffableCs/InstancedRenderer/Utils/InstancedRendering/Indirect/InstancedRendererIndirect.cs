namespace Utils.InstancedRendering.Indirect;

public class InstancedRendererIndirect : InstancedRendererBase
{
	private readonly InstancedRendererIndirectData[] _instancedRendererIndirectDataPerPrototype; //Field offset: 0x120
	private readonly List<InstancedIndirectBatch> _batches; //Field offset: 0x128

	public InstancedRendererIndirect(List<InstancedPrototype> instancedPrototypes, InstancedRendererIndirectData[] instancedRendererIndirectDataPerPrototype, List<OrientedBoundingRect> dynamicCullingRects, bool isLodCrossFadeEnabled, bool isShadowsEnabled, bool isDebugLodsEnabled, float visibleDistanceFactor, float distanceForLodCalculations, uint renderingLayerMask, bool sortInstancesFrontToBack, Shader depthPrePassShader) { }

	protected virtual void ConfigureSortFrontToBackJob(int prototypeIndex, bool isShadowPass, ref SortFrontToBackJob sortFrontToBackJob) { }

	protected virtual void ConfigureWriteInstancesJob(int prototypeIndex, bool sortInstancesFrontToBack, bool isShadowPass, ref WriteInstancesJob writeInstancesJob) { }

	public virtual void Dispose() { }

	protected virtual void Draw() { }

	public virtual void DrawGizmos() { }

	protected virtual ReadOnly<Single> GetLodSwitchOffsetFactorsPerPrototype(int prototypeIndex) { }

	public virtual Material[] GetMaterials() { }

	protected virtual ReadOnly<float4> GetPositionsAndScalesPerPrototype(int prototypeIndex) { }

}

