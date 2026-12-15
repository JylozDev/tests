namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"controlOwner", "seats", "stateTickData"})]
public class CarControllerControlOwnerSystem : System<ValueTuple`3<CarControlOwnerModel, VehicleSeatsModel, CarStateTickDataModel>>
{
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x38

	public CarControllerControlOwnerSystem(Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	protected virtual void Tick(ITick tick) { }

}

