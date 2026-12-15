namespace Utils.ShadowsCullingSystem;

public class ShadowsCuller
{
	private readonly List<MeshRenderer> _renderers; //Field offset: 0x10
	private NativeArray<ShadowCastingMode> _renderersDefaultCastingMode; //Field offset: 0x18
	private NativeArray<ShadowCastingMode> _renderersCurrentCastingMode; //Field offset: 0x28
	private NativeArray<Bounds> _renderersBounds; //Field offset: 0x38
	private NativeList<Int32> _renderersToEnable; //Field offset: 0x48
	private NativeList<Int32> _renderersToDisable; //Field offset: 0x50

	public ShadowsCuller(List<MeshRenderer> renderers) { }

	public void Dispose(JobHandle jobHandle) { }

	public void LateUpdate() { }

	public JobHandle Update(Camera camera, float shadowsCullDistanceSq) { }

}

