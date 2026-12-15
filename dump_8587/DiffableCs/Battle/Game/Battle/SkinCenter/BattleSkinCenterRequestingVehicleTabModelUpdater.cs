namespace Game.Battle.SkinCenter;

public class BattleSkinCenterRequestingVehicleTabModelUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly RegionUserSettlementModel _regionUserSettlementModel; //Field offset: 0x20
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x38
	private readonly SkinCenterLocalization _skinCenterLocalization; //Field offset: 0x40
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x48
	private readonly long _publicId; //Field offset: 0x50
	private readonly VehicleOwnersModel _vehicleOwnersModel; //Field offset: 0x58

	public BattleSkinCenterRequestingVehicleTabModelUpdater(SkinCenterDialogModel dialogModel, RegionUserSettlementModel regionUserSettlementModel, ModalDialogModel modalDialogModel, IBattleEntitiesModel battleEntitiesModel, BattleCharacterModel battleCharacterModel, SkinCenterLocalization skinCenterLocalization, long publicId, VehicleOwnersModel vehicleOwnersModel, GlobalLocalizationKeys globalLocalizationKeys) { }

	private bool HasCarOutsideBase(CarSlotDescription slot, PlotModel plotModel) { }

	private bool HasHelicopterOutsideBase(HelicopterSlotDescription slot, PlotModel plotModel) { }

	private bool IsCurrentCarOutsideBase(PlotModel plotModel) { }

	private bool IsCurrentHelicopterOutsideBase(PlotModel plotModel) { }

	private void OnModalCancel() { }

	private void OnModalOk() { }

	public override void Update() { }

}

