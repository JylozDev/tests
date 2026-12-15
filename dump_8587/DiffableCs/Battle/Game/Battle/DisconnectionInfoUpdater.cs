namespace Game.Battle;

public class DisconnectionInfoUpdater : IUpdater
{
	private readonly TimeModel _time; //Field offset: 0x10
	private readonly DisconnectInfoModel _disconnectInfoModel; //Field offset: 0x18
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x20
	private long _lastPlayerNowTs; //Field offset: 0x28

	public DisconnectionInfoUpdater(TimeModel time, DisconnectInfoModel disconnectInfoModel, RoomConnectionInfo battleConnectionInfo) { }

	public override void Update() { }

}

