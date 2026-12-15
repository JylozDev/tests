namespace Game.Battle.Network;

public class BattleConnectionInfoUpdater : IUpdater
{
	private readonly RegionUserBattleRoomModel _battleRoomModel; //Field offset: 0x10
	private readonly BattleConnectionModel _battleConnectionModel; //Field offset: 0x18
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x20
	private readonly AuthorizationInfo _authorizationInfo; //Field offset: 0x28
	private Byte[] _sessionGuid; //Field offset: 0x30

	public BattleConnectionInfoUpdater(ConnectionState connectionState, RegionUserBattleRoomModel battleRoomModel) { }

	private bool SequenceEqual(Byte[] array1, Byte[] array2) { }

	public override void Update() { }

}

