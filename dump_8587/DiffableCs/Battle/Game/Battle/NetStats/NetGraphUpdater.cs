namespace Game.Battle.NetStats;

public class NetGraphUpdater : IUpdater
{
	private readonly InputsStatsModel _inputsStatsModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly IUpdater _statsGraphUpdater; //Field offset: 0x20
	private readonly IUpdater _inputsStatsUpdater; //Field offset: 0x28
	private readonly IUpdater _interpolationStatsUpdater; //Field offset: 0x30
	private readonly IUpdater _connectionStatsUpdater; //Field offset: 0x38

	public NetGraphUpdater(NetGraphView view, BattleModel battleModel, IBattleInputDataModel battleInputDataModel, RoomConnectionInfo battleConnectionInfo, IRegisterDisposable registerDisposable) { }

	private void ReceiveInputsStats() { }

	public override void Update() { }

}

