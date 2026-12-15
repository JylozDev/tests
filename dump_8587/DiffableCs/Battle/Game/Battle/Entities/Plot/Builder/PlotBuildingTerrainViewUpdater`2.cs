namespace Game.Battle.Entities.Plot.Builder;

public class PlotBuildingTerrainViewUpdater : IUpdater
{
	private readonly PlotConstructionSlotDescription _plotConstructionSlotDescription; //Field offset: 0x0
	private readonly TModel _model; //Field offset: 0x0
	private readonly Func<TValue, IReadOnlyList`1<TerrainCarveZoneDescription>> _carveZonesFunc; //Field offset: 0x0
	private readonly Dictionary<PlotConstructionSlotDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> _wholePlotCarveZones; //Field offset: 0x0
	private readonly PlotBuildingsChangedModel _changedModel; //Field offset: 0x0
	private readonly Func<Boolean> _isViewGenerated; //Field offset: 0x0
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x0
	private readonly Func<TModel, TValue> _getValueFunc; //Field offset: 0x0
	private TValue _oldValue; //Field offset: 0x0
	private int _spotIndex; //Field offset: 0x0

	public PlotBuildingTerrainViewUpdater`2(PlotConstructionSlotDescription plotConstructionSlotDescription, TModel model, PlotSlotModel plotSlotModel, Func<TModel, TValue> getValueFunc, Func<TValue, IReadOnlyList`1<TerrainCarveZoneDescription>> carveZonesFunc, Dictionary<PlotConstructionSlotDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> wholePlotCarveZones, PlotBuildingsChangedModel changedModel, Func<Boolean> isViewGenerated) { }

	public override void Update() { }

}

