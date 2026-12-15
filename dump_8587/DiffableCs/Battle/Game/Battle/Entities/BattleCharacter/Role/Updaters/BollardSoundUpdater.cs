namespace Game.Battle.Entities.BattleCharacter.Role.Updaters;

public class BollardSoundUpdater : IUpdater
{
	private readonly BollardActiveModel _bollardActiveModel; //Field offset: 0x10
	private readonly GameObject _soundEmitter; //Field offset: 0x18
	private readonly Event _availableBollard; //Field offset: 0x20
	private readonly Event _unavailableBollard; //Field offset: 0x28

	public BollardSoundUpdater(BollardActiveModel bollardActiveModel, GameObject soundEmitter, Event availableBollard, Event unavailableBollard, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	public override void Update() { }

}

