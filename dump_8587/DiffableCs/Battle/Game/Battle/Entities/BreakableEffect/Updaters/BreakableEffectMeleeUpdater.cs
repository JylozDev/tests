namespace Game.Battle.Entities.BreakableEffect.Updaters;

public class BreakableEffectMeleeUpdater : IUpdater
{
	private readonly CharactersMeleeAttackModel _charactersMeleeAttackModel; //Field offset: 0x10
	private readonly TimeModel _timeModel; //Field offset: 0x18
	private readonly BreakableEffectsViewModel _breakableEffectsViewModel; //Field offset: 0x20
	private readonly List<ValueTuple`2<Int32, RaycastHit>> _raycastResults; //Field offset: 0x28
	private long _tickIndex; //Field offset: 0x30

	public BreakableEffectMeleeUpdater(BattleModel battleModel, BreakableEffectsViewModel breakableEffectsViewModel) { }

	private void RaycastMelee(Vector3 origin, Vector3 direction) { }

	public override void Update() { }

}

