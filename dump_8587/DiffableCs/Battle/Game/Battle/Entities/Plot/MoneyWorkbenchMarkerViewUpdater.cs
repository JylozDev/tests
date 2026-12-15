namespace Game.Battle.Entities.Plot;

public class MoneyWorkbenchMarkerViewUpdater : UpdaterPoolItem, IUpdater
{
	private BattleModel _battleModel; //Field offset: 0x20
	private Markers3DModel _markers3DModel; //Field offset: 0x28
	private ISettlementHelperModel _settlementHelperModel; //Field offset: 0x30
	private ClientMoneyWorkbenchModel _clientMoneyWorkbenchModel; //Field offset: 0x38
	private IMoneyWorkbenchModel _moneyWorkbenchModel; //Field offset: 0x40
	private Marker3DModel _completeMarkerModel; //Field offset: 0x48
	private Marker3DModel _markerWorkbenchModel; //Field offset: 0x50
	private bool _isActive; //Field offset: 0x58

	public MoneyWorkbenchMarkerViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyWorkbenchMarkerViewUpdater Init(BattleModel battleModel, PlotEntityModel plotEntityModel, IMoneyWorkbenchModel moneyWorkbenchModel, Transform parent, BattleScreenContent battleScreenContent) { }

	protected virtual void OnUpdate() { }

	private bool ShouldDrawCompletedMarker(long playerPublicId) { }

	private void TryAddMarker(Marker3DModel marker3DModel) { }

	private void TryRemoveMarker(Marker3DModel marker3DModel) { }

}

