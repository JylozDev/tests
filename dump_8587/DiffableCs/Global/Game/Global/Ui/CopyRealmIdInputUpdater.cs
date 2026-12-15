namespace Game.Global.UI;

public class CopyRealmIdInputUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly MenuRealmInfoView _view; //Field offset: 0x18
	private readonly Text<LocalizedString, String, Int32> _realmId; //Field offset: 0x20
	private readonly Text _copiedToSystemBuffer; //Field offset: 0x28

	public CopyRealmIdInputUpdater(GlobalModel globalModel, MenuRealmInfoView view, Text copiedToSystemBuffer) { }

	public override void Update() { }

}

