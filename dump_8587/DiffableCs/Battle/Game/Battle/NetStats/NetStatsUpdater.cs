namespace Game.Battle.NetStats;

public class NetStatsUpdater : IUpdater
{
	private const string _percent = "%"; //Field offset: 0x0
	private const string _ms = "ms"; //Field offset: 0x0
	private readonly NetStatsView _view; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly IRoomConnection _connection; //Field offset: 0x20
	private readonly RateValue _extrapolateCount; //Field offset: 0x28
	private readonly StringBuilder _valuesStringBuilder; //Field offset: 0x30
	private string _tickIndexRollback; //Field offset: 0x38

	public NetStatsUpdater(NetStatsView view, BattleModel battleModel, IRoomConnection connection) { }

	private void CountExtrapolates() { }

	public override void Update() { }

	private void UpdateViewStats() { }

}

