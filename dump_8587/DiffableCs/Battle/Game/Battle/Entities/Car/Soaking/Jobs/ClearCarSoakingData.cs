namespace Game.Battle.Entities.Car.Soaking.Jobs;

[BurstCompile]
public struct ClearCarSoakingData : IJob
{
	[WriteOnly]
	public NativeArray<Byte> WetMapPixelData; //Field offset: 0x0
	[WriteOnly]
	public NativeArray<Single> WetMapWeightData; //Field offset: 0x10
	[WriteOnly]
	public NativeArray<Single> WetMapWeightSum; //Field offset: 0x20

	public override void Execute() { }

}

