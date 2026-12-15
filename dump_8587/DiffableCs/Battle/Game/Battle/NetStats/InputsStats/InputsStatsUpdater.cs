namespace Game.Battle.NetStats.InputsStats;

public class InputsStatsUpdater : IUpdater
{
	private readonly InputsStatsModel _model; //Field offset: 0x10
	private readonly IBattleInputDataModel _inputDataModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20

	public InputsStatsUpdater(InputsStatsModel model, IBattleInputDataModel inputDataModel, TimeModel time) { }

	public override void Update() { }

}

