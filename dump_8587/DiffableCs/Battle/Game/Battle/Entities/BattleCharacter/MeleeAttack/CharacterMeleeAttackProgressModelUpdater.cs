namespace Game.Battle.Entities.BattleCharacter.MeleeAttack;

public class CharacterMeleeAttackProgressModelUpdater : IUpdater
{
	private enum AttackTypes : int
	{
		Jab = 0,
		Cross = 1,
	}

	private const float _minProgress = 0; //Field offset: 0x0
	private readonly CharacterMeleeAttackProgressModel _clientMeleeAttack; //Field offset: 0x10
	private readonly BreakColliderModel _breakCollider; //Field offset: 0x18
	private readonly MeleeAttackModel _meleeAttack; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly Int32[] _attacksSequence; //Field offset: 0x30
	private int _attackIndex; //Field offset: 0x38
	private bool _isActive; //Field offset: 0x3C

	public CharacterMeleeAttackProgressModelUpdater(CharacterMeleeAttackProgressModel clientMeleeAttack, MeleeAttackModel meleeAttack, BreakColliderModel breakCollider, INow now) { }

	public override void Update() { }

}

