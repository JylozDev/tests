namespace Game.Battle.SkinCenter;

public class BattleSkinCenterConfirmationAvailableModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly PlayerEntityModel _playerEntityModel; //Field offset: 0x20
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x28
	private readonly RegionUserSettlementModel _regionUserSettlementModel; //Field offset: 0x30
	private readonly SettlementModel _battleSettlementModel; //Field offset: 0x38
	private readonly SkinCenterLocalization _skinCenterLocalization; //Field offset: 0x40
	private readonly SkinsCheatStateModel _skinsCheatStateModel; //Field offset: 0x48
	private readonly LocationDescription _locationDescription; //Field offset: 0x50
	private readonly BattleModeDescription _battleMode; //Field offset: 0x58
	private PlotSlotDescription _plotSlot; //Field offset: 0x60
	private PlotModel _plotModel; //Field offset: 0x68

	public BattleSkinCenterConfirmationAvailableModelUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneModel skinCenterSceneModel, PlayerEntityModel playerEntityModel, WorldEntitiesModel worldEntitiesModel, RegionUserSettlementModel regionUserSettlementModel, SettlementModel battleSettlementModel, SkinCenterLocalization skinCenterLocalization, SkinsCheatStateModel skinsCheatStateModel, LocationDescription locationDescription, BattleModeDescription battleMode) { }

	public override void Update() { }

}

