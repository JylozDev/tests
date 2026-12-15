namespace Game.Global.Clan.Updater;

public class ClanRequestsModelUpdater : IUpdater
{
	private readonly ClanModel _clientClanModel; //Field offset: 0x10
	private readonly RegionUserClientData _regionUserData; //Field offset: 0x18
	private readonly HashSet<Int32> _indexesToRemove; //Field offset: 0x20
	private bool _hasClan; //Field offset: 0x28
	private IDataObserver _requestsObserver; //Field offset: 0x30
	private readonly ReplicationClock _replicationClock; //Field offset: 0x38

	public ClanRequestsModelUpdater(ClanModel clientClanModel, RegionUserClientData regionUserData) { }

	public override void Update() { }

}

