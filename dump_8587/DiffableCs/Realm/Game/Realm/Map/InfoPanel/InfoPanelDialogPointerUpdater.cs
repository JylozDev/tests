namespace Game.Realm.Map.InfoPanel;

public class InfoPanelDialogPointerUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmInfoPanelDialogView _view; //Field offset: 0x18
	private Nullable<Boolean> _isEnterActive; //Field offset: 0x20
	private Nullable<Boolean> _isSoloActive; //Field offset: 0x22
	private Nullable<Boolean> _isPartyActive; //Field offset: 0x24

	public InfoPanelDialogPointerUpdater(RealmModel realmModel, RealmInfoPanelDialogView view) { }

	public override void Update() { }

}

