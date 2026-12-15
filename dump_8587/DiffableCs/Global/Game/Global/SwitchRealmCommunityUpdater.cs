namespace Game.Global;

public class SwitchRealmCommunityUpdater : IUpdater
{
	private readonly SwitchRealmDialogModel _switchRealmDialog; //Field offset: 0x10
	private readonly RealmsInfoModel _realmsInfo; //Field offset: 0x18
	private RealmTypeDescription _realmType; //Field offset: 0x20

	public SwitchRealmCommunityUpdater(SwitchRealmDialogModel switchRealmDialog, RealmsInfoModel realmsInfo) { }

	public override void Update() { }

}

