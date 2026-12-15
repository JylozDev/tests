namespace Game.Global.PopupNotificationDialog;

public class VehicleNotificationDialogModelUpdater : IUpdater
{
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x18
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x20
	private bool _isActive; //Field offset: 0x28

	public VehicleNotificationDialogModelUpdater(RegionUserModel regionUserModel, ModalDialogModel modalDialogModel, GlobalScreenContent globalScreenContent) { }

	private void OpenTrunkClearingDialog() { }

	public override void Update() { }

}

