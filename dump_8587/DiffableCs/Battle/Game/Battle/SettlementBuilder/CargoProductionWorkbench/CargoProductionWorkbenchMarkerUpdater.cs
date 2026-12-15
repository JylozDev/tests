namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

internal class CargoProductionWorkbenchMarkerUpdater : IUpdater
{
	private readonly Markers3DModel _markers3DModel; //Field offset: 0x10
	private readonly CargoProductionWorkbenchModel _model; //Field offset: 0x18
	private readonly Marker3DCargoWorkbenchModel _workbenchMarkerModel; //Field offset: 0x20
	private bool _show; //Field offset: 0x28

	public CargoProductionWorkbenchMarkerUpdater(Markers3DModel markers3DModel, CargoProductionWorkbenchModel model, Transform parent, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	private void TryAddMarker(Marker3DCargoWorkbenchModel markerModel) { }

	private void TryRemoveMarker(Marker3DCargoWorkbenchModel markerModel) { }

	public override void Update() { }

}

