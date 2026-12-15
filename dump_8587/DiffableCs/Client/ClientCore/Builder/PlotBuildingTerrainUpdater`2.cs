namespace ClientCore.Builder;

public class PlotBuildingTerrainUpdater : IClientUpdater
{
	private readonly TModel _model; //Field offset: 0x0
	private readonly Vector3 _slotPosition; //Field offset: 0x0
	private readonly Quaternion _slotOrientation; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x0
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x0
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x0
	private readonly Func<TModel, TValue> _getValueFunc; //Field offset: 0x0
	private readonly Func<TValue, IReadOnlyList`1<TerrainCarveZoneDescription>> _terrainCarveZonesFunc; //Field offset: 0x0
	private TValue _oldValue; //Field offset: 0x0
	private int _spotIndex; //Field offset: 0x0

	public PlotBuildingTerrainUpdater`2(TModel model, Vector3 slotPosition, Quaternion slotOrientation, PhysicsSceneModel physicsSceneModel, PlotSlotModel plotSlotModel, LocationPlotSpotsModel locationPlotSpotsModel, Func<TModel, TValue> getValueFunc, Func<TValue, IReadOnlyList`1<TerrainCarveZoneDescription>> terrainCarveZonesFunc) { }

	private void Add(int spotIndex, TValue description) { }

	private void Remove() { }

	public override void Update() { }

}

