namespace Game.Battle.Inputs.Updaters.Keyboard;

public class KeyboardCarLookInputUpdater : IUpdater
{
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x20
	private readonly BattleActions _actions; //Field offset: 0x28
	private readonly float _topThreshold; //Field offset: 0x30
	private readonly float _bottomThreshold; //Field offset: 0x34
	private readonly Cinemachine3rdPersonFollow _cameraFollow; //Field offset: 0x38

	public KeyboardCarLookInputUpdater(BattleModel battleModel, SensitivityModel sensitivityModel, BattleActions actions, BattleScreenContent battleScreenContent) { }

	public override void Update() { }

}

