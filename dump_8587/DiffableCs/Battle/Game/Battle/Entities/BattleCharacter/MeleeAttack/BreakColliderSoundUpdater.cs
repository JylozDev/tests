namespace Game.Battle.Entities.BattleCharacter.MeleeAttack;

public class BreakColliderSoundUpdater : LODUpdater
{
	private readonly BreakColliderModel _breakColliderModel; //Field offset: 0x18
	private readonly AnimationStateAssistant _assistant; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly Event _meleeAttackSound; //Field offset: 0x30

	public BreakColliderSoundUpdater(BreakColliderModel breakColliderModel, AnimationStateAssistant assistant, GameObject soundEmitter, Event meleeAttackSound) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

