namespace Game.Battle.Tutorial;

public class HubTutorialEnterCarUpdater : IUpdater
{
	private readonly TutorialModel _tutorialModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"marker", "mapMarker"})]
	private readonly Dictionary<VehicleModel, ValueTuple`2<DefaultMarkerModel, IMapMarkerModel>> _vehicleMarkers; //Field offset: 0x28
	private readonly Dictionary<Int32, VehicleEntityView> _vehicleEntityViews; //Field offset: 0x30
	private readonly HashSet<VehicleModel> _toRemove; //Field offset: 0x38
	private bool _isActive; //Field offset: 0x40

	public HubTutorialEnterCarUpdater(TutorialModel tutorialModel, BattleModel battleModel, PartyModel partyModel, Dictionary<Int32, VehicleEntityView> vehicleEntityViews, IRegisterDisposable disposable) { }

	private bool IsFriendlyVehicle(VehicleModel vehicle, PlayerEntityModel player) { }

	private void RemoveMarkers() { }

	private void TrackPossibleCarsToGetIn() { }

	public override void Update() { }

}

