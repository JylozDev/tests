namespace Game.Battle.EntityModel.Player.Debug;

public class ShootingDebugUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public ShootingDebugUpdater <>4__this; //Field offset: 0x10
		public GizmosContainer gizmosContainer; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <.ctor>b__0() { }

	}

	[IsReadOnly]
	private struct Tracer
	{
		[CompilerGenerated]
		private readonly Vector3 <Start>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly Vector3 <End>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		private readonly TracerHit <Hit>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly float <Time>k__BackingField; //Field offset: 0x1C

		public Vector3 End
		{
			[CompilerGenerated]
			 get { } //Length: 19
		}

		public TracerHit Hit
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public Vector3 Start
		{
			[CompilerGenerated]
			 get { } //Length: 18
		}

		public float Time
		{
			[CompilerGenerated]
			 get { } //Length: 6
		}

		public Tracer(Vector3 start, Vector3 end, TracerHit hit, float time) { }

		[CompilerGenerated]
		public Vector3 get_End() { }

		[CompilerGenerated]
		public TracerHit get_Hit() { }

		[CompilerGenerated]
		public Vector3 get_Start() { }

		[CompilerGenerated]
		public float get_Time() { }

	}

	private enum TracerHit : int
	{
		Miss = 0,
		Obstacle = 1,
		Character = 2,
	}

	private const int MaxTracers = 512; //Field offset: 0x0
	private const float SpreadDrawDistance = 5; //Field offset: 0x0
	private const float MarkerScreenSize = 0,04; //Field offset: 0x0
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x10
	private readonly PlayerClientModel _clientModel; //Field offset: 0x18
	private readonly PlayerRotationInputModel _playerRotationInput; //Field offset: 0x20
	private readonly ShotBlockedModel _shotBlockedModel; //Field offset: 0x28
	private readonly ShotBlockedDebugModel _shotBlockedDebugModel; //Field offset: 0x30
	private readonly RecoilDebugModel _recoilDebugModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x48
	private readonly Transform _cameraTransform; //Field offset: 0x50
	private readonly INow _now; //Field offset: 0x58
	private readonly List<Tracer> _tracers; //Field offset: 0x60
	private long _shotTargetTickIndex; //Field offset: 0x68

	public ShootingDebugUpdater(BattleCharacterModel serverModel, PlayerClientModel clientModel, BattleModel battleModel, PhysicsBodiesModel physicsBodiesModel, WeaponViewDescriptions weaponViewDescriptions, BattleScreenView battleScreenView, INow now, IRegisterDisposable registerDisposable) { }

	private void AddNewTracers() { }

	private void OnDrawGizmos() { }

	private void RemoveExpiredTracers() { }

	public override void Update() { }

}

