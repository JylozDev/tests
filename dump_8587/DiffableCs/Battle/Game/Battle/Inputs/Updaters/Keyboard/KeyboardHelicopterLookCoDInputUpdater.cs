namespace Game.Battle.Inputs.Updaters.Keyboard;

public class KeyboardHelicopterLookCoDInputUpdater : IUpdater
{
	private const float _maxDeltaDegree = 160; //Field offset: 0x0
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x20
	private readonly InputAction _lookAction; //Field offset: 0x28
	private readonly InputAction _helicopterRmbCoDAction; //Field offset: 0x30
	private readonly IChangeBufferValue<HelicopterInputSetting> _helicopterInput; //Field offset: 0x38
	private readonly float _topThreshold; //Field offset: 0x40
	private readonly float _bottomThreshold; //Field offset: 0x44
	private Vector2 _direction; //Field offset: 0x48

	public KeyboardHelicopterLookCoDInputUpdater(PlayerRotationInputModel playerRotationInput, IBattleEntitiesModel battleEntitiesModel, SensitivityModel sensitivityModel, InputAction lookAction, InputAction helicopterRMBCoDAction, HelicopterViewDescriptions helicopterViewDescriptions, IChangeBufferValue<HelicopterInputSetting> helicopterInput) { }

	private bool IsDriver(PlayerEntityModel player) { }

	public override void Update() { }

}

