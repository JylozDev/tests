namespace Game.Battle.Inputs.Updaters.Touch;

public class TouchHelicopterAlternativeInputUpdater : IUpdater
{
	private readonly HelicopterControlView _helicopterControlView; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput; //Field offset: 0x20

	public TouchHelicopterAlternativeInputUpdater(HelicopterControlView helicopterControlView, BattleInputModel battleInputModel, IChangeBufferValue<HelicopterInputSetting> helicopterInput) { }

	public override void Update() { }

}

