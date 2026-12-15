namespace Game.Realm.Map.InfoPanel.Updater.Module;

public class InfoPanelLocationStateUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly EnumStateElement<LocationCity> _location; //Field offset: 0x18

	public InfoPanelLocationStateUpdater(RealmModel realmModel, EnumStateElement<LocationCity> location) { }

	public override void Update() { }

}

