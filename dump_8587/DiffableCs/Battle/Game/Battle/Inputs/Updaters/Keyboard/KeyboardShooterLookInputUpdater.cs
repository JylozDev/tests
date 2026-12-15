namespace Game.Battle.Inputs.Updaters.Keyboard;

public class KeyboardShooterLookInputUpdater : IUpdater
{
	private const float _rollChangeSpeed = 3; //Field offset: 0x0
	private readonly float _pitchThreshold; //Field offset: 0x10
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x18
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x20
	private readonly BattleActions _actions; //Field offset: 0x28

	public KeyboardShooterLookInputUpdater(PlayerRotationInputModel playerRotationInput, SensitivityModel sensitivityModel, BattleActions actions) { }

	public override void Update() { }

}

