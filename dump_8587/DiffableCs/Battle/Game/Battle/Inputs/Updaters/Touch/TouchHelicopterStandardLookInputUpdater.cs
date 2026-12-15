namespace Game.Battle.Inputs.Updaters.Touch;

public class TouchHelicopterStandardLookInputUpdater : IUpdater
{
	private const float _changeSpeed = 0,5; //Field offset: 0x0
	private const float _freeLookTimer = 5; //Field offset: 0x0
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly float _topThreshold; //Field offset: 0x20
	private readonly float _bottomThreshold; //Field offset: 0x24
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x28
	private readonly LookView _lookView; //Field offset: 0x30
	private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput; //Field offset: 0x38
	private float _timeLeft; //Field offset: 0x40

	public TouchHelicopterStandardLookInputUpdater(PlayerRotationInputModel playerRotationInput, IBattleEntitiesModel battleEntitiesModel, SensitivityModel sensitivityModel, LookView lookView, float upLookPitchThreshold, float downLookPitchThreshold, IChangeBufferValue<HelicopterInputSetting> helicopterInput) { }

	private void HandleDefaultLook(Vector2 lookInput) { }

	public override void Update() { }

}

