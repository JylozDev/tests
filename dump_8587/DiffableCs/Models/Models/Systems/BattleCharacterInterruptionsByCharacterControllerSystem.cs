namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"character", "swimmingStartEvent", "enteredDeepWaterEvent", "interrupt", "characterCargo", "transform"})]
public class BattleCharacterInterruptionsByCharacterControllerSystem : System<ValueTuple`6<CharacterControllerModel, IEventModel, IEventModel, CharacterInterruptModel, CharacterCargoModel, ITransformModel>>
{
	private readonly IDropCargoModel _dropCargoModel; //Field offset: 0x38
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x40

	public BattleCharacterInterruptionsByCharacterControllerSystem(IDropCargoModel dropCargoModel, IWorldInterruptModel worldInterruptModel) { }

	protected virtual void Tick(ITick tick) { }

}

