namespace Game.Global.EpicOnlineServices;

public class EosGlobalUpdater : IUpdater
{
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	public EosGlobalUpdater(GlobalModel globalModel, RoomConnectionInfo regionUserConnectionInfo, IRoomConnection regionUserRoomConnection, IEosAuthorizer eosAuthorizer) { }

	public override void Update() { }

}

