namespace Game.Battle.Inputs.Updaters.Touch;

public class TouchHelicopterAlternativeLookInputUpdater : IUpdater
{
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly float _topThreshold; //Field offset: 0x18
	private readonly float _bottomThreshold; //Field offset: 0x1C
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x20
	private readonly LookView _lookView; //Field offset: 0x28
	private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput; //Field offset: 0x30

	public TouchHelicopterAlternativeLookInputUpdater(PlayerRotationInputModel playerRotationInput, SensitivityModel sensitivityModel, LookView lookView, float upLookPitchThreshold, float downLookPitchThreshold, IChangeBufferValue<HelicopterInputSetting> helicopterInput) { }

	public override void Update() { }

}

