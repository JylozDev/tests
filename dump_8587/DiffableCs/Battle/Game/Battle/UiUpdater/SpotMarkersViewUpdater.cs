namespace Game.Battle.UiUpdater;

public class SpotMarkersViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<PlotSlotDescription, PlotSlotModel>, Boolean> <>9__20_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <IsFullSettlement>b__20_0(KeyValuePair<PlotSlotDescription, PlotSlotModel> slot) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly SettlementModel _settlementModel; //Field offset: 0x20
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x28
	private readonly IReadOnlyList<LocationPlotSpotsPreset> _plotSpotsPresets; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"index", "model"})]
	private List<ValueTuple`2<Int32, IMapMarkerModel>> _freeSpotMapMarkerModels; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"index", "model"})]
	private List<ValueTuple`2<Int32, IMapMarkerModel>> _freeSpotFlagMapMarkerModels; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"index", "model"})]
	private List<ValueTuple`2<Int32, IMapMarkerModel>> _freeSpotInactiveMapMarkerModels; //Field offset: 0x48
	private readonly HashSet<Int32> _addedFreeSpotMapMarkerIndexes; //Field offset: 0x50
	private readonly HashSet<Int32> _addedFreeSpotFlagMapMarkerIndexes; //Field offset: 0x58
	private readonly HashSet<Int32> _addedFreeSpotInactiveMapMarkerIndexes; //Field offset: 0x60
	private bool _isInitSports; //Field offset: 0x68
	private readonly IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> _plotSlot; //Field offset: 0x70

	public SpotMarkersViewUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, IReadOnlyList<LocationPlotSpotsPreset> plotSpotsPresets) { }

	private void AddSpotMarkers(List<ValueTuple`2<Int32, IMapMarkerModel>> mapMarkerModels, HashSet<Int32> mapMarkerIndexes) { }

	private void ClearAllSpotMarkers(List<ValueTuple`2<Int32, IMapMarkerModel>> mapMarkerModels, HashSet<Int32> mapMarkerIndexes) { }

	private void ClearSpotMarkers(List<ValueTuple`2<Int32, IMapMarkerModel>> mapMarkerModels, HashSet<Int32> mapMarkerIndexes) { }

	private void InitSpotMarkersData() { }

	private bool IsActiveBuildingMapMarker(int index) { }

	private bool IsFullSettlement() { }

	private bool IsShowFreeSpotInactiveMarkers() { }

	private bool IsShowFreeSpotMarkers() { }

	public override void Update() { }

}

