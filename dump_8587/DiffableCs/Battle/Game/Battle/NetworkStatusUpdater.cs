namespace Game.Battle;

public class NetworkStatusUpdater : IUpdater
{
	private const int MaxQueueCount = 100; //Field offset: 0x0
	private readonly IBattleInputDataModel _battleInputDataModel; //Field offset: 0x10
	private readonly IRoomConnection _roomConnectionsBattle; //Field offset: 0x18
	private readonly TimeModel _timeModel; //Field offset: 0x20
	private readonly NetworkConnectionStatusModel _networkConnectionStatusModel; //Field offset: 0x28
	private readonly RoomConnectionInfo _battleConnectionInfo; //Field offset: 0x30
	private readonly HashSet<Int64> _setInputLostTicks; //Field offset: 0x38
	private readonly Queue<Int64> _queueInputLostTicks; //Field offset: 0x40
	private readonly InterpolateLostModel _lostPacketModel; //Field offset: 0x48
	private readonly InterpolateLostModel _lostInputModel; //Field offset: 0x50
	private long _oldTickIndex; //Field offset: 0x58
	private long _sendInput; //Field offset: 0x60
	private long _lostInput; //Field offset: 0x68

	public NetworkStatusUpdater(IBattleInputDataModel battleInputDataModel, IRoomConnection roomConnectionsBattle, TimeModel timeModel, NetworkConnectionStatusModel networkConnectionStatusModel, RoomConnectionInfo battleConnectionInfo) { }

	public override void Update() { }

	private void UpdateInputLost() { }

}

