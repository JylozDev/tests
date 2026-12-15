namespace Game.Battle.UiUpdater;

public class PlotMarkerViewUpdater : IUpdater
{
	private enum PlotBelonging : int
	{
		Self = 0,
		Other = 1,
	}

	private enum PlotOwnerBelonging : int
	{
		Neutral = 0,
		Party = 1,
		Clan = 2,
	}

	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly BattleScreenContent _content; //Field offset: 0x20
	private readonly Vector3 _position; //Field offset: 0x28
	private readonly MapBuildingsModel _mapBuildingsModel; //Field offset: 0x38
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x40
	private readonly MarkersModel _markersModel; //Field offset: 0x48
	private readonly PartyModel _partyModel; //Field offset: 0x50
	private readonly ClanModel _clanModel; //Field offset: 0x58
	private readonly BuildingOwner _plotOwner; //Field offset: 0x60
	private IBuildingMapMarkerModel _mapMarkerModel; //Field offset: 0x68
	private IMarkerModel _partyMarkerModel; //Field offset: 0x70
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, null, "index"})]
	private ValueTuple<PlotBelonging, PlotOwnerBelonging, Int32> _plotInfo; //Field offset: 0x78

	public PlotMarkerViewUpdater(PlotSlotModel plotSlotModel, GlobalModel globalModel, BattleScreenContent content, Vector3 position, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	private IBuildingMapMarkerModel CreatePlotMarker(ValueTuple<PlotBelonging, PlotOwnerBelonging, Int32> plotInfo) { }

	private void Dispose() { }

	private ValueTuple<PlotBelonging, PlotOwnerBelonging, Int32> GetPlotInfo() { }

	public override void Update() { }

}

