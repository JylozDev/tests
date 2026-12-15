namespace Game.Realm;

public class RealmSuicideTimerModelUpdater : IUpdater
{
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x10
	private readonly SettingsDialogModel _model; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public RealmSuicideTimerModelUpdater(GlobalModel globalModel) { }

	public override void Update() { }

}

