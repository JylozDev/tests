namespace Game.Battle.Entities.TaxPoint;

public class TaxCashLockProgressMarkerUpdater : IUpdater
{
	private readonly SettlementCashModel _settlementCashModel; //Field offset: 0x10
	private readonly TaxPointView _view; //Field offset: 0x18
	private readonly MarkersModel _markersModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly ProgressMarkerModel _markerModel; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38

	public TaxCashLockProgressMarkerUpdater(SettlementCashModel settlementCashModel, TaxPointView view, MarkersModel markersModel, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private float GetProgress() { }

	public override void Update() { }

	private void UpdateVisible(bool isVisible) { }

}

