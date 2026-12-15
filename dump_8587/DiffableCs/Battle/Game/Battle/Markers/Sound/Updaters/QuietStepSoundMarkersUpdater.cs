namespace Game.Battle.Markers.Sound.Updaters;

public class QuietStepSoundMarkersUpdater : LODUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly SoundMarkersModel _soundMarkersModel; //Field offset: 0x28
	private readonly BattleCharacterEntityModel _characterModel; //Field offset: 0x30
	private readonly SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x38
	private readonly Transform _rootTransform; //Field offset: 0x40
	private readonly SoundMarkerModel _soundMarkerModel; //Field offset: 0x48
	private CharacterControllerStateDescription _controllerState; //Field offset: 0x50

	public QuietStepSoundMarkersUpdater(GlobalModel globalModel, BattleModel battleModel, BattleCharacterEntityModel characterModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BattleCharacterEntityView view, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

