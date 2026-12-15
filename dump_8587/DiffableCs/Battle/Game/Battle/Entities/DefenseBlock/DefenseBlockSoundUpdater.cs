namespace Game.Battle.Entities.DefenseBlock;

public class DefenseBlockSoundUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public DefenseBlockSoundUpdater <>4__this; //Field offset: 0x10
		public IDisposableContent<SoundEmitterView> emitterContent; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly DefenseBlockPublicModel _defenseBlockPublicModel; //Field offset: 0x10
	private readonly DefenseBlockViewDescriptions _defenseBlockViewDescriptions; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly SoundEmitterView _soundEmitterView; //Field offset: 0x28
	private long _raidLockTs; //Field offset: 0x30
	private bool _isDefenseActive; //Field offset: 0x38
	private bool _isRaided; //Field offset: 0x39
	private bool _isPartiallyRaided; //Field offset: 0x3A

	public DefenseBlockSoundUpdater(BattleModel battleModel, DefenseBlockPublicModel defenseBlockPublicModel, Transform viewTransform, DefenseBlockViewDescriptions defenseBlockViewDescriptions, IComponentInstantiateContent<SoundEmitterView> soundEmitterContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

