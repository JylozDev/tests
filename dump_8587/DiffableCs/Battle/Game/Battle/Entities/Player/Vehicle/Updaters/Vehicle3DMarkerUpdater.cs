namespace Game.Battle.Entities.Player.Vehicle.Updaters;

public class Vehicle3DMarkerUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly Markers3DModel _markersModel; //Field offset: 0x18
	private readonly CharacterInVehiclesModel _charactersInVehiclesModel; //Field offset: 0x20
	private readonly int _vehicleId; //Field offset: 0x28
	private readonly PartyModel _partyModel; //Field offset: 0x30
	private readonly ClanModel _clanModel; //Field offset: 0x38
	private readonly TutorialModel _tutorialModel; //Field offset: 0x40
	private readonly VehicleOwnerModel _vehicleOwnerModel; //Field offset: 0x48
	private readonly VehicleMarkerRootView _markerView; //Field offset: 0x50
	private readonly Vehicle3DMarkerTypeSet _markerTypes; //Field offset: 0x58
	private Marker3DVehicleModel _markerModel; //Field offset: 0x60
	private bool _canDrawMarker; //Field offset: 0x68

	public Vehicle3DMarkerUpdater(BattleModel battleModel, PartyModel partyModel, ClanModel clanModel, TutorialModel tutorialModel, VehicleOwnerModel vehicleOwnerModel, int vehicleId, Vehicle3DMarkerTypeSet markerTypes, VehicleMarkerRootView markerView, IRegisterDisposable registerDisposable) { }

	private MapMarkerType GetMarkerType(PlayerEntityModel player, out int partyIndex, out bool isPartyMarker) { }

	private bool IsPartyMemberInside(BattleCharacterModel playerModel) { }

	private bool IsVehicleOccupied() { }

	private void RemoveMarker() { }

	public override void Update() { }

}

