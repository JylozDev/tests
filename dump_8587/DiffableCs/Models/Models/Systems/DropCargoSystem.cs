namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"dropCargoEvent", "cargoModel", "transformModel", "characterControllerModel"})]
public class DropCargoSystem : System<ValueTuple`4<IEventModel, CharacterCargoModel, ITransformModel, CharacterControllerModel>>
{
	private readonly IDropCargoModel _dropCargoModel; //Field offset: 0x38

	public DropCargoSystem(IDropCargoModel dropCargoModel) { }

	protected virtual void Tick(ITick tick) { }

}

