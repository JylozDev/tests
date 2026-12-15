namespace Game.Battle.UiUpdater;

public class EntitiesMarkersUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IUpdater _updater; //Field offset: 0x18
	private bool _isPlayerInsideVehicle; //Field offset: 0x20
	private List<CopVehicleEntityMarkerModel> _copVehicleMarkerModels; //Field offset: 0x28

	public EntitiesMarkersUpdater(BattleModel battleModel, IRegisterDisposable registerDisposable, MapMarkerType mapMarkerType, IEnumerable<IEntityMarkerModel> markerModels, PartyModel partyModel) { }

	private void CheckPlayerCarHasPoliceRadioUpgrade() { }

	private void SetEnableRadioUpgradeInCar(bool enable) { }

	public override void Update() { }

}

