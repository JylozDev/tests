namespace Game.Battle.SettlementBuilder.Slot;

public class CargoExchangeWorkbenchMarkerUpdater : IUpdater
{
	private readonly Markers3DModel _markers3DModel; //Field offset: 0x10
	private readonly CargoExchangeWorkbenchSlotModel _model; //Field offset: 0x18
	private readonly Marker3DCargoWorkbenchModel _workbenchMarkerModel; //Field offset: 0x20
	private bool _show; //Field offset: 0x28

	public CargoExchangeWorkbenchMarkerUpdater(Markers3DModel markers3DModel, CargoExchangeWorkbenchSlotModel model, Transform parent, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	private void TryAddMarker(Marker3DCargoWorkbenchModel markerModel) { }

	private void TryRemoveMarker(Marker3DCargoWorkbenchModel markerModel) { }

	public override void Update() { }

}

