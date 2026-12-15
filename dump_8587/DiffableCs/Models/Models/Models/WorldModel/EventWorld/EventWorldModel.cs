namespace Models.Models.WorldModel.EventWorld;

public class EventWorldModel
{
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x10
	private readonly Dictionary<Int32, VehicleModel> _vehicles; //Field offset: 0x18
	private readonly OccupiedCharacterSlotsModel _occupiedCharacterSlotsModel; //Field offset: 0x20

	public EventWorldModel(Dictionary<Int32, BattleCharacterModel> battleCharacters, Dictionary<Int32, VehicleModel> vehicles, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel) { }

	public bool TryGetBattleCharacterByEventInitiator(int initiatorEntityId, out BattleCharacterModel battleCharacterModel) { }

}

