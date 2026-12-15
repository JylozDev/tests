namespace Game.Battle.Entities.BattleCharacter.MeleeAttack;

public class CharacterMeleeAttackHitSoundUpdater : LODUpdater
{
	private readonly SurfaceTypeViewDescriptions _surfaceTypeViewDescriptions; //Field offset: 0x18
	private readonly MeleeAttackModel _meleeAttack; //Field offset: 0x20
	private readonly BreakColliderModel _breakColliderModel; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly GameObject _soundEmitter; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private long _lastTs; //Field offset: 0x48

	public CharacterMeleeAttackHitSoundUpdater(SurfaceTypeViewDescriptions surfaceTypeViewDescriptions, MeleeAttackModel meleeAttack, BreakColliderModel breakColliderModel, IBattleEntitiesModel battleEntitiesModel, GameObject soundEmitter, INow now) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

