namespace ClientCore.Builder;

public class LocationPlotSpotsModelUpdater : IClientUpdater
{
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x10
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x18
	private bool _contains; //Field offset: 0x20
	private int _spotIndex; //Field offset: 0x24
	private bool _isLocked; //Field offset: 0x28
	private int _lockedSpotIndex; //Field offset: 0x2C

	public LocationPlotSpotsModelUpdater(PlotSlotModel plotSlotModel, LocationPlotSpotsModel locationPlotSpotsModel) { }

	public override void Update() { }

	private void UpdateSlotLockedArea() { }

	private void UpdateSlotSpot() { }

}

