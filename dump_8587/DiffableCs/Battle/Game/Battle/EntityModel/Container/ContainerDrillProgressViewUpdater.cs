namespace Game.Battle.EntityModel.Container;

public class ContainerDrillProgressViewUpdater : UpdaterPoolItem, IStoppedUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <IsPlayerInBuilding>b__14_0(int _) { }

	}

	private readonly List<PhysicsBodyId> _overlapResults; //Field offset: 0x20
	private ContainerModel _containerModel; //Field offset: 0x28
	private LocationBuildingDescription _building; //Field offset: 0x30
	private IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private INow _now; //Field offset: 0x40
	private ProgressMarkerModel _markerModel; //Field offset: 0x48
	private MarkersModel _markersModel; //Field offset: 0x50
	private bool _isVisible; //Field offset: 0x58

	public ContainerDrillProgressViewUpdater() { }

	private override void Core.Updater.IStoppedUpdater.Update() { }

	protected virtual void Dispose() { }

	private float GetProgress() { }

	public ContainerDrillProgressViewUpdater Init(ContainerModel containerModel, LocationBuildingDescription building, BattleModel battleModel, ContainerEntityView view) { }

	private bool IsPlayerInBuilding(PhysicsBodyId playerBodyId) { }

	protected virtual void OnUpdate() { }

	public override void Stop() { }

	private void UpdateVisible(bool isVisible) { }

}

