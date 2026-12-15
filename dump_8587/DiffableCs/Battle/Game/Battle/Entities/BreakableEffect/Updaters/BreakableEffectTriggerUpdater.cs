namespace Game.Battle.Entities.BreakableEffect.Updaters;

public class BreakableEffectTriggerUpdater : IUpdater
{
	private readonly TimeModel _timeModel; //Field offset: 0x10
	private readonly BreakableEffectsViewModel _breakableEffectsViewModel; //Field offset: 0x18

	public BreakableEffectTriggerUpdater(TimeModel timeModel, BreakableEffectsViewModel breakableEffectsViewModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__2_0() { }

	private void AddTrigger(BreakableEffectData breakableEffectData) { }

	private void OnTriggerEnter(int spatialStructId, Collider entityCollider) { }

	private void RemoveTrigger(BreakableEffectData breakableEffectData) { }

	public override void Update() { }

}

