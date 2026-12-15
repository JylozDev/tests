namespace Game.Battle.EntityModel.BattleCharacter;

public class CharacterJumpSoundUpdater : LODUpdater
{
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x18
	private readonly Event _soundEvent; //Field offset: 0x20
	private readonly GameObject _objectEventView; //Field offset: 0x28
	private CharacterControllerStateDescription _oldState; //Field offset: 0x30

	public CharacterJumpSoundUpdater(IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, GameObject objectEventView, Event soundEvent) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

