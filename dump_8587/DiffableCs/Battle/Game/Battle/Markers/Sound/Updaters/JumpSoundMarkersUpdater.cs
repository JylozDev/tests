namespace Game.Battle.Markers.Sound.Updaters;

public class JumpSoundMarkersUpdater : LODUpdater
{
	private const float _fallDistanceThreshold = 0,01; //Field offset: 0x0
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly SoundMarkersModel _soundMarkersModel; //Field offset: 0x28
	private readonly BattleCharacterEntityModel _characterModel; //Field offset: 0x30
	private readonly SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x38
	private readonly Transform _rootTransform; //Field offset: 0x40
	private readonly SoundMarkerModel _soundMarkerModel; //Field offset: 0x48
	private CharacterControllerStateDescription _controllerState; //Field offset: 0x50
	private float _startFallingY; //Field offset: 0x58

	public JumpSoundMarkersUpdater(GlobalModel globalModel, BattleModel battleModel, BattleCharacterEntityModel characterModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BattleCharacterEntityView view, IRegisterDisposable registerDisposable) { }

	private void HandleGrounding(CharacterControllerStateDescription previousState, CharacterControllerStateDescription currentState) { }

	private void HandleJump(CharacterControllerStateDescription previousState, CharacterControllerStateDescription currentState) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

