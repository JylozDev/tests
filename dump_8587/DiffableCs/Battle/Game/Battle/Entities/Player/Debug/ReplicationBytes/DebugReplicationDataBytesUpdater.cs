namespace Game.Battle.Entities.Player.Debug.ReplicationBytes;

public class DebugReplicationDataBytesUpdater : IUpdater
{
	private readonly Single[] _percentiles; //Field offset: 0x10
	private readonly DebugBattleReplicationModel _debugBattleReplicationModel; //Field offset: 0x18
	private readonly DebugReplicationDataBytesView _view; //Field offset: 0x20

	public DebugReplicationDataBytesUpdater(BattleScreenView battleScreenView, DebugBattleReplicationModel debugBattleReplicationModel) { }

	private void PrintResult(ReplicationSequencesModel sequences) { }

	private int ToBytes(int bits) { }

	public override void Update() { }

}

