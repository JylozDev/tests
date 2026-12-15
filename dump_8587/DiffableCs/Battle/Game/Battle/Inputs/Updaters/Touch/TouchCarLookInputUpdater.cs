namespace Game.Battle.Inputs.Updaters.Touch;

public class TouchCarLookInputUpdater : IUpdater
{
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly float _topThreshold; //Field offset: 0x18
	private readonly float _bottomThreshold; //Field offset: 0x1C
	private readonly SensitivityModel _sensitivityModel; //Field offset: 0x20
	private readonly LookView _lookView; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly Cinemachine3rdPersonFollow _cameraFollow; //Field offset: 0x38

	public TouchCarLookInputUpdater(BattleModel battleModel, SensitivityModel sensitivityModel, LookView lookView, BattleScreenContent battleScreenContent) { }

	public override void Update() { }

}

