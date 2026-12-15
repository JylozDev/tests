namespace Game.Battle.UiUpdater;

public class CopVehicleEntityMarkerUpdater : IUpdater
{
	private readonly CopVehicleEntityMarkerModel _markerModel; //Field offset: 0x10
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly MapMarkerType _mapMarkerType; //Field offset: 0x28
	private VehicleMapMarkerModel _mapMarkerModel; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38
	private int _inVehiclePartyMembersCount; //Field offset: 0x3C

	public CopVehicleEntityMarkerUpdater(CopVehicleEntityMarkerModel markerModel, MapMarkersModel mapMarkersModel, PartyModel partyModel, MapMarkerType mapMarkerType, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private UserColorType <Update>b__8_0() { }

	private void Dispose() { }

	public override void Update() { }

}

