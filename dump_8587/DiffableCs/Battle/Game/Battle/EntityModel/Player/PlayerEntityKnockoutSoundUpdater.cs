namespace Game.Battle.EntityModel.Player;

public class PlayerEntityKnockoutSoundUpdater : IUpdater
{
	private const int _maxDelay = 500; //Field offset: 0x0
	private readonly IPrimitiveModel<Int32> _lastKnockoutTickIndexModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private readonly int _maxTicksDelay; //Field offset: 0x30
	private int _lastKnockoutTickIndex; //Field offset: 0x34

	public PlayerEntityKnockoutSoundUpdater(IRegisterDisposable registerDisposable, IPrimitiveModel<Int32> lastKnockoutTickIndexModel, TimeModel time, GameObject soundEmitter, Event soundEvent) { }

	[CompilerGenerated]
	private void <.ctor>b__7_0() { }

	public override void Update() { }

}

