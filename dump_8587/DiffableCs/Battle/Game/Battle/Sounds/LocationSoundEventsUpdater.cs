namespace Game.Battle.Sounds;

public class LocationSoundEventsUpdater : IUpdater
{
	private const int _regularGridCellSize = 30; //Field offset: 0x0
	private const int _regularGridCalculationRadius = 45; //Field offset: 0x0
	private const int _transitionDuration = 2; //Field offset: 0x0
	private readonly LocationSoundsModel _locationSoundsModel; //Field offset: 0x10
	private readonly RegularGrid _regularGrid; //Field offset: 0x18
	private readonly IUpdater _regularGridUpdater; //Field offset: 0x20
	private readonly BidirectionalDictionary<AkEvent, Int32> _eventGridIds; //Field offset: 0x28
	private int _id; //Field offset: 0x30

	public LocationSoundEventsUpdater(LocationSoundsModel locationSoundsModel, LocationDescription locationDescription, IBattleEntitiesModel battleEntitiesModel, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	private void CreateEvents() { }

	private void OnStartElement(int id) { }

	private void OnStopElement(int id) { }

	private void RemoveEvents() { }

	public override void Update() { }

}

