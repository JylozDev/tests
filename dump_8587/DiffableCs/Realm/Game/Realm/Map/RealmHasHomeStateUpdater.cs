namespace Game.Realm.Map;

public class RealmHasHomeStateUpdater : IUpdater
{
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x10
	private readonly StateGroup _hasHomeState; //Field offset: 0x18
	private int _lastState; //Field offset: 0x20

	public RealmHasHomeStateUpdater(GlobalModel globalModel, RealmUiView uiView) { }

	public override void Update() { }

}

