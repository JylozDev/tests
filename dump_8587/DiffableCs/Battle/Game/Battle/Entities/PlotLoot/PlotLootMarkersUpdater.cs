namespace Game.Battle.Entities.PlotLoot;

public class PlotLootMarkersUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly Transform _markerRoot; //Field offset: 0x18
	private readonly DefaultMarkerModel _markerModel; //Field offset: 0x20
	private readonly Marker3DTimerModel _marker3DModel; //Field offset: 0x28

	public PlotLootMarkersUpdater(BattleModel battleModel, PlotLootModel model, BuildingLootView view, BuildingLootViewDescription viewDescription, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

