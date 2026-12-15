namespace Game.Battle.BurnoutSmokeVfxSpawner;

public class BurnoutSmokeVfxModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"carWheelClientData", "vfx", "lightProbesGraphicsBufferId", "transform"})]
	public readonly List<ValueTuple`4<CarWheelClientData, BurnoutSmokeVfx, Int32, Transform>> AddedVfxes; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"carWheelClientData", "vfx"})]
	public readonly List<ValueTuple`2<CarWheelClientData, BurnoutSmokeVfx>> RemovedVfxes; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"carWheelClientData", "vfx", "velocity"})]
	public readonly List<ValueTuple`3<CarWheelClientData, BurnoutSmokeVfx, Single>> VfxesToChangeSmokeThickness; //Field offset: 0x20

	public BurnoutSmokeVfxModel() { }

	public void Clear() { }

}

