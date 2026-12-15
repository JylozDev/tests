namespace Game.Global.UI.SideMenu.Dialog.Updaters;

public class SideMenuVipPlateUpdater : IUpdater
{
	private readonly VipModel _vipModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	private readonly SideMenuDialogView _view; //Field offset: 0x20
	private bool _isVipActive; //Field offset: 0x28

	public SideMenuVipPlateUpdater(VipModel vipModel, INow now, SideMenuDialogView view) { }

	public override void Update() { }

	private void UpdateIsVipActive(bool isVipActive) { }

	private void UpdateTimerText() { }

}

