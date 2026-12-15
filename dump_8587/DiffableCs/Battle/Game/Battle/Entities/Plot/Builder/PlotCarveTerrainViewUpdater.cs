namespace Game.Battle.Entities.Plot.Builder;

public class PlotCarveTerrainViewUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x18
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x20
	private readonly Dictionary<PlotConstructionSlotDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> _wholePlotCarveZones; //Field offset: 0x28
	private readonly PlotBuildingsChangedModel _buildingsChangedModel; //Field offset: 0x30
	private IRegisterDisposable _registerDisposable; //Field offset: 0x38
	private IRegisterDisposable _rdMesh; //Field offset: 0x40
	private IRegisterDisposable _rdLodMesh; //Field offset: 0x48
	private LocationPlotSpotView _dirtyPlotSpotView; //Field offset: 0x50

	public PlotCarveTerrainViewUpdater(BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, PlotSlotModel plotSlotModel, Dictionary<PlotConstructionSlotDescription, IReadOnlyList`1<TerrainCarveZoneDescription>> wholePlotCarveZones, IRegisterDisposable disposable, PlotBuildingsChangedModel buildingsChangedModel) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	private bool CanInitializeTerrain() { }

	public override void Update() { }

}

