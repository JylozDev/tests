namespace Game.Global;

public class SwitchRealmButtonInteractableUpdater : IUpdater
{
	private readonly SwitchRealmDialogView _view; //Field offset: 0x10
	private readonly ModalInputFieldModel _searchRealmInputModel; //Field offset: 0x18
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x20
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x28
	private readonly RegionUserRealmModel _realmModel; //Field offset: 0x30
	private readonly UserRegionModel _userRegionModel; //Field offset: 0x38
	private readonly RealmsInfoModel _realmsInfoModel; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly Action _validation; //Field offset: 0x50

	public SwitchRealmButtonInteractableUpdater(SwitchRealmDialogView view, ModalInputFieldModel searchRealmInputModel, SwitchRealmDialogModel switchRealmDialog, NetworkStatusModel networkStatusModel, RegionUserRealmModel realmModel, UserRegionModel userRegionModel, RealmsInfoModel realmsInfoModel, INow now) { }

	private bool IsCurrentRealm(RealmEntry selected) { }

	public override void Update() { }

}

