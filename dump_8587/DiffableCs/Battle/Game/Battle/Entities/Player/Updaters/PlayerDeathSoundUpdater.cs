namespace Game.Battle.Entities.Player.Updaters;

public class PlayerDeathSoundUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Event soundEvent; //Field offset: 0x10
		public GameObject soundEmitter; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x10
	private bool _isInit; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private BattleCharacterState _previousState; //Field offset: 0x30

	public PlayerDeathSoundUpdater(bool isInstant, GameObject soundEmitter, Event soundEvent, IBattleCharacterStateModel stateModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

