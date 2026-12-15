namespace ClientCore.Builder;

public class LocationPlotSpotsUpdater : IClientUpdater
{
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x10
	private readonly SettlementModel _settlementModel; //Field offset: 0x18
	private readonly LocationDescription _locationDescription; //Field offset: 0x20
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x28

	public LocationPlotSpotsUpdater(LocationPlotSpotsModel locationPlotSpotsModel, SettlementModel settlementModel, LocationDescription locationDescription, WorldEntitiesModel worldEntitiesModel) { }

	public override void Update() { }

}

