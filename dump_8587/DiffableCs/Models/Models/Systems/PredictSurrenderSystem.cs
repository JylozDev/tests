namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "surrenderRequest", "validationModel", "surrenderModel", "cargoModel", "characterInterruptModel"})]
public class PredictSurrenderSystem : System<ValueTuple`6<Int32, RequestModel`1<SurrenderInputDescription>, CharacterValidationModel, SurrenderModel, CharacterCargoModel, CharacterInterruptModel>>
{
	private readonly IDropCargoModel _dropCargoModel; //Field offset: 0x38

	public PredictSurrenderSystem(IDropCargoModel dropCargoModel) { }

	protected virtual void Tick(ITick tick) { }

}

