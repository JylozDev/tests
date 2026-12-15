namespace Game.Battle.Player;

public class AimByKillUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public AimByKillUpdater <>4__this; //Field offset: 0x10
		public AimPointerView aimPointerView; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__0() { }

	}

	private const int _maxDelay = 500; //Field offset: 0x0
	private readonly int _maxTicksDelay; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly IPrimitiveModel<Int32> _lastKillTickIndexModel; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly Event _soundEvent; //Field offset: 0x30
	private readonly AimPointerView _aimPointerView; //Field offset: 0x38
	private int _lastKillTickIndex; //Field offset: 0x40

	public AimByKillUpdater(TimeModel time, IPrimitiveModel<Int32> lastKillTickIndexModel, GameObject soundEmitter, Event soundEvent, AimPointerView aimPointerView, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

