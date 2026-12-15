namespace Game.Battle.Entities.TaxPoint;

public class TaxPointMarkersUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly TaxPointMarkerModel _taxPointModel; //Field offset: 0x18
	private readonly MapMarkersModel _mapMarkers; //Field offset: 0x20
	private readonly MarkersModel _hudMarkers; //Field offset: 0x28
	private readonly IMarkerModel _hudMarkerHasTaxPointMarkerModel; //Field offset: 0x30
	private readonly MapMarkerViewDescription _mapMarkerViewSettlementTaxPointNotificationDescription; //Field offset: 0x38
	private readonly StaticMapMarkerModel _mapMarkerHasTaxPointMarkerModel; //Field offset: 0x40
	private bool _hasActiveTaxes; //Field offset: 0x48
	private bool _isHudMarkerActive; //Field offset: 0x49
	private bool _isMapMarkerActive; //Field offset: 0x4A

	public TaxPointMarkersUpdater(BattleModel battleModel, Transform viewMarkerRoot, BattleScreenContent battleScreenContent, IMarkerModel hudHasTaxMarkerModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__10_0() { }

	public override void Update() { }

}

