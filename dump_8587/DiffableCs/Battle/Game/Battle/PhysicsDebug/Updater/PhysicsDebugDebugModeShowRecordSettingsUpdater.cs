namespace Game.Battle.PhysicsDebug.Updater;

public class PhysicsDebugDebugModeShowRecordSettingsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PhysicsDebugCarView, GameObject> <>9__6_0; //Field offset: 0x8
		public static Func<PhysicsDebugHelicopterView, GameObject> <>9__6_1; //Field offset: 0x10
		public static Func<PhysicsDebugBattleCharacterView, GameObject> <>9__6_2; //Field offset: 0x18
		public static Func<PhysicsDebugKinematicObjectsControllerView, GameObject> <>9__6_3; //Field offset: 0x20
		public static Func<PhysicsDebugCarView, GameObject> <>9__6_4; //Field offset: 0x28
		public static Func<PhysicsDebugHelicopterView, GameObject> <>9__6_5; //Field offset: 0x30
		public static Func<PhysicsDebugBattleCharacterView, GameObject> <>9__6_6; //Field offset: 0x38
		public static Func<PhysicsDebugKinematicObjectsControllerView, GameObject> <>9__6_7; //Field offset: 0x40
		public static Func<PhysicsDebugCarView, GameObject> <>9__6_8; //Field offset: 0x48
		public static Func<PhysicsDebugHelicopterView, GameObject> <>9__6_9; //Field offset: 0x50
		public static Func<PhysicsDebugBattleCharacterView, GameObject> <>9__6_10; //Field offset: 0x58
		public static Func<PhysicsDebugKinematicObjectsControllerView, GameObject> <>9__6_11; //Field offset: 0x60

		private static <>c() { }

		public <>c() { }

		internal GameObject <Update>b__6_0(PhysicsDebugCarView view) { }

		internal GameObject <Update>b__6_1(PhysicsDebugHelicopterView view) { }

		internal GameObject <Update>b__6_10(PhysicsDebugBattleCharacterView view) { }

		internal GameObject <Update>b__6_11(PhysicsDebugKinematicObjectsControllerView view) { }

		internal GameObject <Update>b__6_2(PhysicsDebugBattleCharacterView view) { }

		internal GameObject <Update>b__6_3(PhysicsDebugKinematicObjectsControllerView view) { }

		internal GameObject <Update>b__6_4(PhysicsDebugCarView view) { }

		internal GameObject <Update>b__6_5(PhysicsDebugHelicopterView view) { }

		internal GameObject <Update>b__6_6(PhysicsDebugBattleCharacterView view) { }

		internal GameObject <Update>b__6_7(PhysicsDebugKinematicObjectsControllerView view) { }

		internal GameObject <Update>b__6_8(PhysicsDebugCarView view) { }

		internal GameObject <Update>b__6_9(PhysicsDebugHelicopterView view) { }

	}

	private readonly PhysicsDebugModel _model; //Field offset: 0x10
	private readonly PhysicsDebugView _view; //Field offset: 0x18
	private bool _lastDebugModeShowServer; //Field offset: 0x20
	private bool _lastDebugModeShowClient; //Field offset: 0x21
	private bool _lastDebugModeShowView; //Field offset: 0x22

	public PhysicsDebugDebugModeShowRecordSettingsUpdater(PhysicsDebugModel model, PhysicsDebugView view) { }

	private void SetEnabledForSpawnedEntities(IEnumerable<GameObject> spawnedEntities, bool enabled) { }

	public override void Update() { }

}

