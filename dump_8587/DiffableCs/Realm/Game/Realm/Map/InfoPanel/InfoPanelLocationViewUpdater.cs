namespace Game.Realm.Map.InfoPanel;

public class InfoPanelLocationViewUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmInfoModuleView _view; //Field offset: 0x18
	private readonly LocationDescription _locationDescription; //Field offset: 0x20

	public InfoPanelLocationViewUpdater(RealmModel realmModel, RealmInfoModuleView view, LocationDescription locationDescription) { }

	public override void Update() { }

}

