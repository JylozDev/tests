namespace Game.Battle.Entities.Car.Soaking.Jobs;

[BurstCompile]
public struct UpdateCarSoakingData : IJob
{
	[ReadOnly]
	public NativeArray<float3> WaterTestPositionsOS; //Field offset: 0x0
	[ReadOnly]
	public float4x4 GroupLocalToWorldMatrix; //Field offset: 0x10
	[ReadOnly]
	public NativeList<OrientedBoundingBox> IntersectingWaterZones; //Field offset: 0x50
	[ReadOnly]
	public NativeList<Single> IntersectingWaterZonesMaxYWS; //Field offset: 0x58
	[ReadOnly]
	public float DryingSpeed; //Field offset: 0x60
	[ReadOnly]
	public float DryingSpeedMinimal; //Field offset: 0x64
	[ReadOnly]
	public float SoakingStartOffsetY; //Field offset: 0x68
	[ReadOnly]
	public float SoakingCompleteOffsetY; //Field offset: 0x6C
	[ReadOnly]
	public float DeltaTime; //Field offset: 0x70
	[ReadOnly]
	public float RenderBoundsMinPositionYWS; //Field offset: 0x74
	[ReadOnly]
	public float RenderBoundsSizeY; //Field offset: 0x78
	[WriteOnly]
	public NativeArray<Single> WetMapWeightSum; //Field offset: 0x80
	[WriteOnly]
	public NativeArray<Byte> WetMapPixelData; //Field offset: 0x90
	public NativeArray<Single> WetMapWeightData; //Field offset: 0xA0

	public override void Execute() { }

	private static bool IsPointAboveWaterZone(in OrientedBoundingBox obb, float3 point) { }

	private static float MoveTowards(float current, float target, float maxDelta) { }

}

