namespace Game.Battle.Sounds;

public class LocationSoundGeometryUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Int32> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__28_0(int _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public AkRoom incomingRoom; //Field offset: 0x10

		public <>c__DisplayClass35_0() { }

		internal void <CreateRoom>b__0(int _, Collider otherCollider) { }

		internal void <CreateRoom>b__1(int _, Collider otherCollider) { }

	}

	private const int _regularGridCellSize = 50; //Field offset: 0x0
	private const int _regularGridEnableRadius = 100; //Field offset: 0x0
	private const int _regularGridDisableRadius = 150; //Field offset: 0x0
	private const int _roomToneRegularGridCellSize = 30; //Field offset: 0x0
	private const int _roomToneRegularGridRadius = 45; //Field offset: 0x0
	private const int _maxPendingPerFrame = 2; //Field offset: 0x0
	private readonly LocationSoundsModel _locationSoundsModel; //Field offset: 0x10
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x18
	private readonly RegularGrid _enableRegularGrid; //Field offset: 0x20
	private readonly RegularGrid _disableRegularGrid; //Field offset: 0x28
	private readonly RegularGrid _roomToneRegularGrid; //Field offset: 0x30
	private readonly IUpdater[] _regularGridUpdater; //Field offset: 0x38
	private readonly Dictionary<AkRoom, List`1<Int32>> _roomGridIds; //Field offset: 0x40
	private readonly Dictionary<AkRoomPortal, Int32> _portalGridIds; //Field offset: 0x48
	private readonly Dictionary<AkRoom, Int32> _roomCollisionIds; //Field offset: 0x50
	private readonly Dictionary<AkRoom, List`1<Int32>> _roomToneGridIds; //Field offset: 0x58
	private readonly Dictionary<Int32, AkRoom> _roomByToneGridIds; //Field offset: 0x60
	private readonly Dictionary<AkRoom, Int32> _roomToneCellsCount; //Field offset: 0x68
	private readonly Dictionary<Int32, MonoBehaviour> _geometryComponentByGridIds; //Field offset: 0x70
	private readonly Dictionary<MonoBehaviour, Bounds> _geometryComponentBounds; //Field offset: 0x78
	private readonly Dictionary<MonoBehaviour, Int32> _geometryComponentActiveCells; //Field offset: 0x80
	private readonly HashSet<MonoBehaviour> _geometryComponentsToEnable; //Field offset: 0x88
	private readonly List<MonoBehaviour> _roomsToEnable; //Field offset: 0x90
	private readonly List<MonoBehaviour> _portalsToEnable; //Field offset: 0x98
	private readonly List<MonoBehaviour> _roomsToDisable; //Field offset: 0xA0
	private readonly List<MonoBehaviour> _portalsToDisable; //Field offset: 0xA8
	private readonly bool _hasAvx2; //Field offset: 0xB0
	private int _id; //Field offset: 0xB4

	public LocationSoundGeometryUpdater(LocationSoundsModel locationSoundsModel, LocationDescription locationDescription, IBattleEntitiesModel battleEntitiesModel, BattleCameraModel cameraModel, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	private List<Int32> AddToGeometryRegularGrids(MonoBehaviour component, Bounds bounds) { }

	private List<Int32> AddToRoomToneRegularGrid(AkRoom room, Bounds bounds) { }

	private void CreateObjects() { }

	private void CreatePortal(AkRoomPortal incomingPortal) { }

	private void CreateRoom(AkRoom incomingRoom) { }

	private void DisableGeometry(List<MonoBehaviour> pending, ref int budget) { }

	private void Dispose() { }

	private void EnableGeometry(List<MonoBehaviour> geometryComponents, ref int budget) { }

	private int GetNearestPendingIndex(List<MonoBehaviour> geometryComponents, Vector3 position) { }

	private void OnStartDisableElement(int id) { }

	private void OnStartEnableElement(int id) { }

	private void OnStartRoomTone(int id) { }

	private void OnStopDisableElement(int id) { }

	private void OnStopRoomTone(int id) { }

	private void RemoveFromRegularGrids(int id) { }

	private void RemoveObjects() { }

	private void RemovePortal(AkRoomPortal removingPortal) { }

	private void RemoveRoom(AkRoom removingRoom) { }

	private void SetTargetState(MonoBehaviour component, bool isEnabled) { }

	public override void Update() { }

	private void UpdateObjects() { }

}

