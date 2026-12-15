namespace Game.Battle.UiUpdater;

public class SafeDoorDrillProgressViewUpdater : IStoppedUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <IsPlayerInBuilding>b__16_0(int _) { }

	}

	private readonly SafeDoorModel _safeDoorModel; //Field offset: 0x10
	private readonly LocationBuildingDescription _building; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly List<PhysicsBodyId> _overlapResults; //Field offset: 0x30
	private readonly ProgressMarkerModel _markerModel; //Field offset: 0x38
	private readonly MarkersModel _markersModel; //Field offset: 0x40
	private readonly SafeDoorViewDescription _safeDoorViewDescription; //Field offset: 0x48
	private bool _isVisible; //Field offset: 0x50
	private bool _isUnlockInProcess; //Field offset: 0x51
	private long _extendUnlockEndTs; //Field offset: 0x58

	public SafeDoorDrillProgressViewUpdater(SafeDoorModel safeDoorModel, LocationBuildingDescription building, BattleModel battleModel, Vector3 worldPosition, IRegisterDisposable registerDisposable, BattleScreenContent battleScreenContent) { }

	private float GetProgress() { }

	private bool IsPlayerInBuilding(PhysicsBodyId playerBodyId) { }

	public override void Stop() { }

	public override void Update() { }

	private void UpdateVisible(bool isVisible) { }

}

