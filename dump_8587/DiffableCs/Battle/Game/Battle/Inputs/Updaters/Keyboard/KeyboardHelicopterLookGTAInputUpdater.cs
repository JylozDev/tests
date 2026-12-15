namespace Game.Battle.Inputs.Updaters.Keyboard;

public class KeyboardHelicopterLookGTAInputUpdater : IUpdater
{
	private const float _pitchRollAngleDamp = 6,5; //Field offset: 0x0
	private const float _yawAngleDamp = 1,2; //Field offset: 0x0
	private const float _freeLookTimer = 3; //Field offset: 0x0
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x20
	private readonly InputAction _lookAction; //Field offset: 0x28
	private readonly InputAction _helicopterRMBGRAAction; //Field offset: 0x30
	private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput; //Field offset: 0x38
	private readonly float _topThreshold; //Field offset: 0x40
	private readonly float _bottomThreshold; //Field offset: 0x44
	private readonly float _rollThreshold; //Field offset: 0x48
	private float _timeLeft; //Field offset: 0x4C
	private Vector2 _offset; //Field offset: 0x50

	public KeyboardHelicopterLookGTAInputUpdater(PlayerRotationInputModel playerRotationInput, IBattleEntitiesModel battleEntitiesModel, SensitivityModel sensitivityModel, InputAction lookAction, InputAction helicopterRmbgraAction, HelicopterViewDescriptions helicopterViewDescriptions, IChangeBufferValue<HelicopterInputSetting> helicopterInput) { }

	private void HandleDefaultLook(Vector2 lookInput, float roll) { }

	public override void Update() { }

}

