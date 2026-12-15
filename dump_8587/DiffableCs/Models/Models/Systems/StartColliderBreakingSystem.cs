namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"breakColliderModel", "validationModel", "meleeAttackModel", "interruptModel"})]
public class StartColliderBreakingSystem : System<ValueTuple`4<BreakColliderModel, CharacterValidationModel, MeleeAttackModel, CharacterInterruptModel>>
{
	private readonly Dictionary<Int32, BreakableColliderModel> _breakableColliderModels; //Field offset: 0x38
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x40

	public StartColliderBreakingSystem(Dictionary<Int32, BreakableColliderModel> breakableColliderModels, IWorldInterruptModel worldInterruptModel) { }

	protected virtual void Tick(ITick tick) { }

}

