namespace Game.Battle.Entities.BattleCharacter.Dirtying;

public class CharacterDirtyingLevelViewUpdater : LODUpdater
{
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x18
	private readonly CharacterControllerGroundModel _characterControllerGroundModel; //Field offset: 0x20
	private readonly CharacterCustomizationView _customizationView; //Field offset: 0x28
	private readonly CharacterRelativeVelocityModel _relativeVelocity; //Field offset: 0x30
	private readonly CharacterSpeedModel _speedModel; //Field offset: 0x38
	private readonly DirtyingLevelSettings _dirtyingLevelSettings; //Field offset: 0x40
	private float _currentLevel; //Field offset: 0x48

	public CharacterDirtyingLevelViewUpdater(CharacterCustomizationView customizationView, BattleCharacterModel characterModel, CharacterClientModel client, DirtyingLevelSettings dirtyingLevelSettings) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

