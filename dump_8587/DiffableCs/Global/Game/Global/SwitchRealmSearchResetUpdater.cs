namespace Game.Global;

public class SwitchRealmSearchResetUpdater : IUpdater
{
	private readonly ModalInputFieldModel _searchRealmInputModel; //Field offset: 0x10
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x18
	private readonly RealmsInfoModel _realmsInfo; //Field offset: 0x20

	public SwitchRealmSearchResetUpdater(ModalInputFieldModel searchRealmInputModel, SwitchRealmDialogModel switchRealmDialog, RealmsInfoModel realmsInfo) { }

	public override void Update() { }

}

