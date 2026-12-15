namespace Game.Battle.Entities.Car.Soaking;

public class CarSoakingMechanic : IDisposable
{
	private static readonly int _shaderWetMap; //Field offset: 0x0
	private static readonly int _shaderGroupBoundsCenterOS; //Field offset: 0x4
	private static readonly int _shaderGroupBoundsSize; //Field offset: 0x8
	private static readonly int _shaderGroupParentTransformWorldToLocal; //Field offset: 0xC
	private readonly CarSoakingView _view; //Field offset: 0x10
	private readonly CarRendererGroupSoakingData[] _carRendererGroupSoakingDatas; //Field offset: 0x18
	private readonly CarSoakingModel _model; //Field offset: 0x20
	private readonly WorldWaterZonesClientModel _waterZonesModel; //Field offset: 0x28
	private readonly List<Int32> _carRendererGroupToUpdate; //Field offset: 0x30
	private NativeList<OrientedBoundingBox> _intersectingWaterZones; //Field offset: 0x38
	private NativeList<Single> _intersectingWaterZonesMaxYWS; //Field offset: 0x40
	private NativeList<JobHandle> _jobHandles; //Field offset: 0x48
	private JobHandle _combinedJobHandle; //Field offset: 0x50
	private OrientedBoundingBox[] _waterZonesOrientedBoundingBoxesBuffer; //Field offset: 0x60

	private static CarSoakingMechanic() { }

	public CarSoakingMechanic(CarSoakingView view, CarSoakingModel model, WorldWaterZonesClientModel waterZonesModel, int startWaterZonesCapacity = 16) { }

	public void Clear() { }

	public override void Dispose() { }

	public void DrawUsingGizmos() { }

	private Bounds GetBoundsInParentTransformObjectSpace(RendererGroup rendererGroup, Transform mainCarTransform) { }

	private Span<OrientedBoundingBox> GetWaterZonesOrientedBoundingBoxesBuffer(int length) { }

	public void LateUpdate() { }

	public void Update(float dryingSpeed, float dryingSpeedMinimal, float soakingStartOffsetY, float soakingCompleteOffsetY) { }

	private void UpdateWetTextureAndSetupForMaterials() { }

	private void VoxelizeRendererGroup(RendererGroup rendererGroup, Transform mainCarTransform, float wetMapVoxelSize, out int3 wetMapSize, out Bounds boundsOS) { }

}

