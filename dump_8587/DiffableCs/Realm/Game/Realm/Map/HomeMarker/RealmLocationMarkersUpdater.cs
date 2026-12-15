namespace Game.Realm.Map.HomeMarker;

public class RealmLocationMarkersUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly ClickableItemsModel<LocationDescription> _markerItems; //Field offset: 0x18
	private readonly RealmMapMarkersModel _markersModel; //Field offset: 0x20
	private readonly LoadingModel _loadingModel; //Field offset: 0x28
	private bool _isShowed; //Field offset: 0x30

	public RealmLocationMarkersUpdater(GlobalModel globalModel, RealmModel realmModel, RealmGridView realmGridView, PooledLoadedComponentContent<RealmLocationMarkerView> iconMarkerInstantiate, Transform parentUI, LocationNameViewDescriptions locationDescription, ClickableItemsModel<LocationDescription> markerItems, IRegisterDisposable registerDisposable) { }

	private void CreateIconMarker(PooledLoadedComponentContent<RealmLocationMarkerView> iconMarkerInstantiate, Transform parentUI, LocationNameViewDescriptions locationDescription, LocationDescription description, RealmLocationView location) { }

	private void Dispose() { }

	public override void Update() { }

	private void UpdateView() { }

}

