namespace Game.Battle.Blind;

public class BlindViewUpdater : IUpdater
{
	private readonly BlindedStateModel _blindedStateModel; //Field offset: 0x10
	private readonly GrenadesExplosionsModel _explosionsModel; //Field offset: 0x18
	private readonly IBattleCharacterStateModel _battleCharacterStateModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly Event _blindEvent; //Field offset: 0x30
	private readonly GameObject _soundEmitter; //Field offset: 0x38
	private readonly INow _now; //Field offset: 0x40
	private readonly BlindedEffectViewDescriptions _effectViewDescriptions; //Field offset: 0x48
	private readonly Camera _camera; //Field offset: 0x50
	private bool _wasBlind; //Field offset: 0x58
	private Vector2 _flashExplosionNormalizedScreenUv; //Field offset: 0x5C
	private long _lastBlindedStartTick; //Field offset: 0x68
	private float _frontMaskOpacity; //Field offset: 0x70
	private bool _isBlindedSeveralTimes; //Field offset: 0x74

	public BlindViewUpdater(BlindedStateModel blindedStateModel, GrenadesExplosionsModel explosionsModel, IBattleCharacterStateModel battleCharacterStateModel, TimeModel time, BlindedEffectViewDescriptions effectViewDescriptions, Event blindEvent, GameObject soundEmitter, Camera camera, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__14_0() { }

	private float GetProgress() { }

	public override void Update() { }

	private void UpdateLastExplosionPosition() { }

}

