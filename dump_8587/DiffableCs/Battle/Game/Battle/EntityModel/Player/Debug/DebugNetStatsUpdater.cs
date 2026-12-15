namespace Game.Battle.EntityModel.Player.Debug;

public class DebugNetStatsUpdater : IUpdater
{
	private readonly DebugNetStatsView _view; //Field offset: 0x10
	private readonly DebugNetModel _debugNetModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly IRoomConnection _connection; //Field offset: 0x28
	private readonly RoomConnectionInfo _connectionInfo; //Field offset: 0x30
	private readonly PacketStatsModel _packetStatsModel; //Field offset: 0x38

	public DebugNetStatsUpdater(DebugNetStatsView view, BattleModel battleModel, IRoomConnection connection, RoomConnectionInfo connectionInfo) { }

	private void CountExtrapolates() { }

	public override void Update() { }

	private void UpdateViewStats() { }

}

