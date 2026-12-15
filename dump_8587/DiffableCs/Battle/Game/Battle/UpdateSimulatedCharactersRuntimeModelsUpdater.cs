namespace Game.Battle;

public class UpdateSimulatedCharactersRuntimeModelsUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly ContentCacheModel _contentCacheModel; //Field offset: 0x20
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x28
	private readonly Dictionary<Int32, VehicleModel> _vehicles; //Field offset: 0x30
	private readonly Dictionary<Int32, CarModel> _cars; //Field offset: 0x38
	private readonly Dictionary<Int32, HelicopterModel> _helicopters; //Field offset: 0x40

	public UpdateSimulatedCharactersRuntimeModelsUpdater(WorldEntitiesModel worldEntitiesModel, IBattleEntitiesModel battleEntitiesModel, TimeModel time, ContentCacheModel contentCacheModel) { }

	private bool TryGetCharacterSimulatedModel(int entityId, out BattleCharacterModel battleCharacterModel) { }

	private bool TryGetVehiclePivotTransform(int vehicleEntityId, long simulatedTickIndex, out Vector3 pivotWorldPosition, out Quaternion pivotWorldOrientation) { }

	public override void Update() { }

	private void UpdateCharacterByVehicleSeat(long simulatedTickIndex, BattleCharacterModel battleCharacterModel) { }

}

