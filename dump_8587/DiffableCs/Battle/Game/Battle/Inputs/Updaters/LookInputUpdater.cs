namespace Game.Battle.Inputs.Updaters;

public class LookInputUpdater : IUpdater
{
	private const float _lookDirectionEpsSqr = 1E-05; //Field offset: 0x0
	private const float _shootingLookDirectionEpsSqr = 9,999999E-09; //Field offset: 0x0
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x10
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x18
	private readonly ShotIntentionModel _shotIntentionModel; //Field offset: 0x20
	private Vector2 _lookDirection; //Field offset: 0x28

	public LookInputUpdater(PlayerRotationInputModel playerRotationInput, BattleInputModel battleInputModel, ShotIntentionModel shotIntentionModel) { }

	public override void Update() { }

}

