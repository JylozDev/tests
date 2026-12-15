namespace Game.Battle.Markers.Sound.Updaters;

public class ShotSoundMarkersUpdater : LODUpdater
{
	private readonly SoundMarkersModel _soundMarkersModel; //Field offset: 0x18
	private readonly BattleCharacterEntityModel _characterModel; //Field offset: 0x20
	private readonly SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x28
	private readonly Transform _rootTransform; //Field offset: 0x30
	private readonly SoundMarkerModel _soundMarkerModel; //Field offset: 0x38

	public ShotSoundMarkersUpdater(SoundMarkersModel soundMarkersModel, BattleCharacterEntityModel characterModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, BattleCharacterEntityView view, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

