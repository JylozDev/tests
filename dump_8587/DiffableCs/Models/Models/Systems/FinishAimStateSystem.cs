namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"aiming", "aimStateModel"})]
public class FinishAimStateSystem : System<ValueTuple`2<AimingModel, AimStateModel>>
{

	public FinishAimStateSystem() { }

	protected virtual void Tick(ITick tick) { }

}

