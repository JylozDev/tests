namespace Game.Battle.Entities.Player.Updaters;

public class BecomeRobberPlayerSoundUpdater : IUpdater
{
	private readonly BecomeRobberModel _becomeRobberModel; //Field offset: 0x10
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly BattleCharacterViewDescription _battleCharacterViewDescription; //Field offset: 0x20
	private bool _wasActive; //Field offset: 0x28

	public BecomeRobberPlayerSoundUpdater(BecomeRobberModel becomeRobberModel, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	public override void Update() { }

}

