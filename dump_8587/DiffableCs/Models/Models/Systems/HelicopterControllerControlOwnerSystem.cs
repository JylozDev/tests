namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"controlOwner", "seats"})]
public class HelicopterControllerControlOwnerSystem : System<ValueTuple`2<HelicopterControlOwnerModel, VehicleSeatsModel>>
{
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x38

	public HelicopterControllerControlOwnerSystem(Dictionary<Int32, BattleCharacterModel> battleCharacters) { }

	protected virtual void Tick(ITick tick) { }

}

