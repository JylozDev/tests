namespace ClientCore.Prediction.BattleInputUpdater;

public class BattleInputUpdater : IBattleInputUpdater
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly IBattleInputDataModel _battleInputDataModel; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private bool _hasDelayedInput; //Field offset: 0x28

	public BattleInputUpdater(IBattleInputDataModel battleInputDataModel, BattleInputModel battleInputModel, TimeModel time) { }

	public override void Update() { }

}

