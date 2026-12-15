namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"triggerBodyId", "signalModel"})]
public class MetalDetectorCheckSystem : System<ValueTuple`2<PhysicsBodyId, IPrimitiveModel`1<Boolean>>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IInventorySlotModel, Boolean> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CheckCharacterHasEquip>b__7_0(IInventorySlotModel item) { }

	}

	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x48
	private readonly List<PhysicsBodyId> _touches; //Field offset: 0x50

	public MetalDetectorCheckSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, WorldEntitiesModel worldEntitiesModel) { }

	private bool CheckCharacterHasEquip(BattleCharacterModel model) { }

	private bool FindEquippedCharactersInsideZone(PhysicsBodyId triggerBodyId) { }

	protected virtual void Tick(ITick tick) { }

}

