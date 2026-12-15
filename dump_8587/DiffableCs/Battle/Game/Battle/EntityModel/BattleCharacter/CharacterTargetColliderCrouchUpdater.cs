namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterTargetColliderCrouchUpdater : IUpdater
{
	private readonly CharacterCrouchModel _crouch; //Field offset: 0x10
	private readonly PhysicsCharacterConfig _physicsCharacterConfig; //Field offset: 0x18
	private readonly CapsuleCollider _targetCollider; //Field offset: 0x20

	public CharacterTargetColliderCrouchUpdater(CharacterCrouchModel crouch, PhysicsCharacterConfig physicsCharacterConfig, CapsuleCollider targetCollider) { }

	public override void Update() { }

}

