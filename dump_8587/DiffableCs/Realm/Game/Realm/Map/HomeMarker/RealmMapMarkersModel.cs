namespace Game.Realm.Map.HomeMarker;

public class RealmMapMarkersModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"locationDescription", "marker"})]
	public readonly List<ValueTuple`2<LocationDescription, Location>> LocationMarkers; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sectorDescription", "settlementDescription", "marker"})]
	public readonly List<ValueTuple`3<SectorDescription, SettlementDescription, Home>> HomeMarkers; //Field offset: 0x18

	public RealmMapMarkersModel() { }

}

