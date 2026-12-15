namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"linearVelocity", "dirtLevelModel", "wheels", "isTouchGround", "surfaceType"})]
public class CarControllerDirtLevelSystem : System<ValueTuple`3<VelocityModel, VehicleDirtLevelModel, ValueTuple`2<IPrimitiveModel`1<Boolean>, IPrimitiveModel`1<Byte>>[]>>
{
	private readonly DirtyingLevelSettings _dirtyingLevelSettings; //Field offset: 0x38

	public CarControllerDirtLevelSystem(DirtyingLevelSettings dirtyingSettings) { }

	protected virtual void Tick(ITick tick) { }

}

