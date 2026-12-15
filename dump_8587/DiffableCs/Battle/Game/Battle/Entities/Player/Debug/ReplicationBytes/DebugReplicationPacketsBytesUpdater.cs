namespace Game.Battle.Entities.Player.Debug.ReplicationBytes;

public class DebugReplicationPacketsBytesUpdater : IUpdater
{
	private readonly Single[] _percentiles; //Field offset: 0x10
	private readonly DebugBattleReplicationModel _debugBattleReplicationModel; //Field offset: 0x18
	private readonly DebugReplicationPacketsBytesView _view; //Field offset: 0x20

	public DebugReplicationPacketsBytesUpdater(BattleScreenView battleScreenView, DebugBattleReplicationModel debugBattleReplicationModel) { }

	private void PrintResult(ReplicationSequencesModel sequences) { }

	public override void Update() { }

}

