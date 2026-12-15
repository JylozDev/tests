namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"validationModel", "interactModel", "positionModel"})]
public class StopInteractSystem : System<ValueTuple`3<CharacterValidationModel, InteractModel, IPositionModel>>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38

	public StopInteractSystem(WorldEntitiesModel worldEntitiesModel) { }

	protected virtual void Tick(ITick tick) { }

}

