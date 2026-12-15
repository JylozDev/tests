namespace Game.Battle.Entities.BattleCharacter.MeleeAttack;

public class CharacterMeleeAttackAnimationUpdater : LODUpdater
{
	private const float TransitionTime = 0,25; //Field offset: 0x0
	private readonly CharacterAnimationView _view; //Field offset: 0x18
	private readonly CharacterMeleeAttackProgressModel _meleeAttack; //Field offset: 0x20
	private readonly BattleStanceModel _battleStance; //Field offset: 0x28
	private bool _inBoxingStance; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x31
	private float _boxingValue; //Field offset: 0x34
	private float _targetBoxingValue; //Field offset: 0x38

	public CharacterMeleeAttackAnimationUpdater(CharacterAnimationView view, CharacterMeleeAttackProgressModel meleeAttack, BattleStanceModel battleStance) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void UpdateBoxingStance() { }

	private void UpdateMeleeAttack() { }

}

