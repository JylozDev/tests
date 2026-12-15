namespace ClientCore.Prediction.ForceSendBattleInputUpdater;

public class ForceSendInputUpdater : IForceSendInputUpdater
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private long _inputTickIndexToGuaranteedDelivery; //Field offset: 0x20
	private bool _needForceSendInput; //Field offset: 0x28

	public ForceSendInputUpdater(BattleInputModel battleInputModel, TimeModel time) { }

	public override void Update() { }

}

