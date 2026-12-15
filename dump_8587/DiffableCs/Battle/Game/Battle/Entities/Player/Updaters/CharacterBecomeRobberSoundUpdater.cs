namespace Game.Battle.Entities.Player.Updaters;

public class CharacterBecomeRobberSoundUpdater : LODUpdater
{
	private readonly BecomeRobberModel _becomeRobberModel; //Field offset: 0x18
	private readonly GameObject _soundEmitter; //Field offset: 0x20
	private readonly Event _soundEvent; //Field offset: 0x28
	private bool _wasActive; //Field offset: 0x30

	public CharacterBecomeRobberSoundUpdater(BecomeRobberModel becomeRobberModel, GameObject soundEmitter, Event soundEvent, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

