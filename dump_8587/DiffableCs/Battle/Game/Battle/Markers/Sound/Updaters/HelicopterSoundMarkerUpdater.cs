namespace Game.Battle.Markers.Sound.Updaters;

public class HelicopterSoundMarkerUpdater : LODUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleModel _battleModel; //Field offset: 0x20
	private readonly VehicleModel _vehicleModel; //Field offset: 0x28
	private readonly SoundMarkersModel _soundMarkersModel; //Field offset: 0x30
	private readonly SoundMarkerDescription _soundMarkerDescription; //Field offset: 0x38
	private readonly Transform _rootTransform; //Field offset: 0x40
	private readonly SoundMarkerModel _soundMarkerModel; //Field offset: 0x48

	public HelicopterSoundMarkerUpdater(GlobalModel globalModel, BattleModel battleModel, VehicleModel vehicleModel, SoundMarkerViewDescriptions soundMarkerViewDescriptions, VehicleEntityView editor, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

}

