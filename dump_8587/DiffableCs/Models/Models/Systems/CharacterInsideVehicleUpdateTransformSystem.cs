namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "transform", "replicatedTransformModel", "inVehicleModel", "stateModel"})]
public class CharacterInsideVehicleUpdateTransformSystem : System<ValueTuple`5<Int32, ITransformModel, CharacterReplicatedTransformModel, InVehicleModel, IBattleCharacterStateModel>>
{
	private const float _eps = 1E-05; //Field offset: 0x0
	private readonly VehiclesWorldModel _vehicles; //Field offset: 0x38
	private readonly WorldTickData _worldTickData; //Field offset: 0x40

	public CharacterInsideVehicleUpdateTransformSystem(VehiclesWorldModel vehicles, WorldTickData worldTickData) { }

	protected virtual void Tick(ITick tick) { }

}

