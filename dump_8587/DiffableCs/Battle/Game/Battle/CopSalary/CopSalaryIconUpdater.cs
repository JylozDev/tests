namespace Game.Battle.CopSalary;

public class CopSalaryIconUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly LocationScreenViewModel _locationScreenViewModel; //Field offset: 0x18
	private readonly MarkersModel _markersModel; //Field offset: 0x20
	private readonly MapMarkersModel _mapMarkersModel; //Field offset: 0x28
	private readonly MapMarkerViewDescription _mapMarkerViewDescription; //Field offset: 0x30
	private StaticMapMarkerModel _staticMapMarkerModel; //Field offset: 0x38
	private DefaultMarkerModel _defaultMarkerModel; //Field offset: 0x40

	public CopSalaryIconUpdater(IBattleEntitiesModel battleEntitiesModel, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, IRegisterDisposable registerDisposable) { }

	private void RemoveMarkers() { }

	public override void Update() { }

}

