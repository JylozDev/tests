namespace Game.Battle.Entities.Player.Updaters;

public class GrenadeTrajectoryUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GrenadeDescription, Int64> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal long <GetMaxTriggerTimer>b__9_0(GrenadeDescription d) { }

	}

	private const int _collisionsCount = 0; //Field offset: 0x0
	private const SimpleDotPhysicsState _flyPhysicsState = 0; //Field offset: 0x0
	private readonly GrenadePathModel _pathModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x20
	private readonly RaycastModel _raycastModel; //Field offset: 0x28
	private readonly HitBoxesModel _hitBoxesModel; //Field offset: 0x30
	private readonly PlayerRotationInputModel _playerRotationInputModel; //Field offset: 0x38

	public GrenadeTrajectoryUpdater(GrenadePathModel pathModel, IBattleEntitiesModel battleEntitiesModel, PhysicsSceneModel physicsSceneModel, RaycastModel raycastModel, HitBoxesModel hitBoxesModel, PlayerRotationInputModel playerRotationInputModel, TimeModel timeModel) { }

	private long GetMaxTriggerTimer() { }

	public override void Update() { }

}

