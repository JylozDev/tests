namespace Game.Battle.Inputs.Updaters.Touch;

public class TouchShooterLookInputUpdater : IUpdater
{
	private const float _rollChangeSpeed = 3; //Field offset: 0x0
	private readonly float _pitchThreshold; //Field offset: 0x10
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x18
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x20
	private readonly LookView _lookView; //Field offset: 0x28
	private readonly PointerButtonView _shotRight; //Field offset: 0x30
	private readonly LookView _shotRightLookView; //Field offset: 0x38

	public TouchShooterLookInputUpdater(PlayerRotationInputModel playerRotationInput, SensitivityModel sensitivityModel, TouchUiView touchUiView) { }

	public override void Update() { }

}

