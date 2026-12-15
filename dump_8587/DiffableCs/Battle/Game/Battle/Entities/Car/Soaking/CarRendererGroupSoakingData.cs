namespace Game.Battle.Entities.Car.Soaking;

public class CarRendererGroupSoakingData
{
	private NativeArray<Byte> _wetMapPixelData; //Field offset: 0x10
	private NativeArray<Single> _wetMapWeightData; //Field offset: 0x20
	private NativeArray<Single> _wetMapWeightSum; //Field offset: 0x30
	private NativeArray<float3> _waterTestPositionsOS; //Field offset: 0x40
	public readonly Texture3D WetMap; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Bounds <BoundsOS>k__BackingField; //Field offset: 0x58

	public Bounds BoundsOS
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public bool IsCompletelyDry
	{
		 get { } //Length: 24
	}

	public CarRendererGroupSoakingData(float wetMapVoxelSize, int3 wetMapSize, Bounds boundsOS) { }

	public void ApplyChangesToWetMap() { }

	private void CalculateWetMapPositionData(float wetMapVoxelSize, int3 wetMapSize) { }

	public void Dispose(JobHandle jobHandle) { }

	public void DrawUsingGizmos(Transform groupParentTransform) { }

	[CompilerGenerated]
	public Bounds get_BoundsOS() { }

	public bool get_IsCompletelyDry() { }

	public JobHandle ScheduleClear() { }

	public JobHandle ScheduleUpdate(Transform groupParentTransform, NativeList<OrientedBoundingBox> intersectingWaterZones, NativeList<Single> intersectingWaterZonesMaxYWS, float dryingSpeed, float dryingSpeedMinimal, float soakingStartOffsetY, float soakingCompleteOffsetY) { }

}

