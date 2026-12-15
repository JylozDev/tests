namespace Game.Battle.Map.MapDistrictName;

public class MapDistrictNameUpdater : IUpdater
{
	private readonly MapDistrictNamesModel _mapDistrictNamesModel; //Field offset: 0x10
	private readonly PooledLoadedComponentContent<MapDistrictNameView> _template; //Field offset: 0x18
	private readonly Transform _viewContainer; //Field offset: 0x20
	private readonly MapMarkerViewDescriptions _mapMarkerViewDescriptions; //Field offset: 0x28
	private readonly MapConfigModel _mapConfigModel; //Field offset: 0x30
	private readonly float _mapScale; //Field offset: 0x38
	private readonly float _minimapScale; //Field offset: 0x3C
	private readonly Dictionary<MapDistrictNameModel, IDisposableContent`1<MapDistrictNameView>> _viewsDict; //Field offset: 0x40
	private bool _isMinimap; //Field offset: 0x48
	private float _cameraSize; //Field offset: 0x4C

	public MapDistrictNameUpdater(BattleModel battleModel, BattleScreenContent battleScreenContent, Transform viewContainer, DeviceModel deviceModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__10_0() { }

	private void CreateNew() { }

	private void Remove() { }

	public override void Update() { }

	private void UpdateExisting() { }

}

