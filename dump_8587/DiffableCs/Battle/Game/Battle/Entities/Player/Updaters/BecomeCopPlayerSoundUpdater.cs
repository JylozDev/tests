namespace Game.Battle.Entities.Player.Updaters;

public class BecomeCopPlayerSoundUpdater : IUpdater
{
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x10
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly Event _becomeCopEvent; //Field offset: 0x20
	private bool _wasCop; //Field offset: 0x28

	public BecomeCopPlayerSoundUpdater(BattleCharacterModel serverModel, GameObject soundEmitter, Event becomeCopEvent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	public override void Update() { }

}

