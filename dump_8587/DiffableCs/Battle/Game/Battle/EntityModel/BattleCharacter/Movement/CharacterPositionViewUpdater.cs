namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public class CharacterPositionViewUpdater : IUpdater
{
	private readonly IMovementModel _movementModel; //Field offset: 0x10
	private readonly CharacterMovementView _movementView; //Field offset: 0x18
	private readonly Color _color; //Field offset: 0x20
	private readonly Vector2 _rect; //Field offset: 0x30

	public CharacterPositionViewUpdater(IMovementModel movementModel, CharacterMovementView movementView, Color color) { }

	public override void Update() { }

}

