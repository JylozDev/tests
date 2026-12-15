namespace ClientCore.Updaters;

public class UpdateCharactersRuntimeModelsUpdater : IClientUpdater
{
	private readonly IDataModels _dataModels; //Field offset: 0x10
	private readonly IUpdatedEntitiesModel _updatedEntitiesModel; //Field offset: 0x18
	private readonly int _playerEntityId; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly ContentCacheModel _contentCacheModel; //Field offset: 0x30
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x38
	private readonly Dictionary<Int32, VehicleModel> _vehicles; //Field offset: 0x40
	private readonly Dictionary<Int32, Int64> _updatedCharactersByTickIndex; //Field offset: 0x48
	private long _lastServerUpdateTs; //Field offset: 0x50

	public UpdateCharactersRuntimeModelsUpdater(IDataModels dataModels, WorldEntitiesModel worldEntitiesModel, IUpdatedEntitiesModel updatedEntitiesModel, int playerEntityId, TimeModel time, ContentCacheModel contentCacheModel) { }

	private bool IsCharacterChanged(BattleCharacterModel battleCharacterModel, IDataModel characterDataModel, out long newTickIndex) { }

	private bool IsCharacterVehicleChanged(BattleCharacterModel battleCharacterModel, out long newTickIndex) { }

	private bool NeedUpdateCharacter(BattleCharacterModel battleCharacterModel, IDataModel characterDataModel, out long newDataTickIndex) { }

	public override void Update() { }

	private void UpdateCharacterByVehicleSeat(BattleCharacterModel battleCharacterModel) { }

}

