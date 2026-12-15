namespace Game.Realm.Map.InfoPanel;

public class RealmInfoPanelIntentionUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private RealmSelection _lastSelection; //Field offset: 0x18

	public RealmInfoPanelIntentionUpdater(RealmModel realmModel) { }

	public override void Update() { }

}

