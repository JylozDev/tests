namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"knockdownRequest", "knockdown", "transformModel", "knockdownLeaveState", "interrupt", "desiredYawModel", "character"})]
public class StartKnockdownSystem : System<ValueTuple`7<RequestModel`1<Vector3>, KnockdownModel, ITransformModel, KnockdownLeaveStateModel, CharacterInterruptModel, DesiredYawModel, CharacterControllerModel>>
{
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x38

	public StartKnockdownSystem(IWorldInterruptModel worldInterruptModel) { }

	private ValueTuple<Single, Boolean> CalculateDefaultKnockdownParams(ITransformModel transformModel, in Vector3 knockdownDirection) { }

	private ValueTuple<Single, Boolean> CalculateSwimmingKnockdownParams(ITransformModel transformModel) { }

	protected virtual void Tick(ITick tick) { }

}

