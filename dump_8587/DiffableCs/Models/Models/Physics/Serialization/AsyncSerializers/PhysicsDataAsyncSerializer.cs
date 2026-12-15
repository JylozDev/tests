namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsDataAsyncSerializer : IAsyncSerializer<PhysicsData>, ISerializer<PhysicsData>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, PhysicsData>> <>t__builder; //Field offset: 0x8
		public PhysicsDataAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, BVHTreeData> <getBakedStaticTreeResult>5__2; //Field offset: 0x20
		private IEither<Unit, PhysicsStaticShapesData> <getBakedStaticShapesResult>5__3; //Field offset: 0x28
		private IEither<Unit, PhysicsLinkedListData`1<StaticBodyData>> <getBakedStaticBodiesResult>5__4; //Field offset: 0x30
		private IEither<Unit, BVHTreeData> <getRuntimeStaticTreeResult>5__5; //Field offset: 0x38
		private IEither<Unit, PhysicsShapesData> <getRuntimeStaticShapesResult>5__6; //Field offset: 0x40
		private IEither<Unit, PhysicsLinkedListData`1<RigidBodyData>> <getRuntimeStaticBodiesResult>5__7; //Field offset: 0x48
		private IEither<Unit, PhysicsRegularGridData> <getRuntimeDynamicRegularGridResult>5__8; //Field offset: 0x50
		private IEither<Unit, PhysicsShapesData> <getRuntimeDynamicShapesResult>5__9; //Field offset: 0x58
		private IEither<Unit, PhysicsLinkedListData`1<RigidBodyData>> <getRuntimeDynamicBodiesResult>5__10; //Field offset: 0x60
		private IEither<Unit, PhysicsLinkedListData`1<ConstraintPointersData>> <getConstraintPointersResult>5__11; //Field offset: 0x68
		private IEither<Unit, PhysicsConstraintsData> <getConstraintsResult>5__12; //Field offset: 0x70
		private IEither<Unit, PhysicsLinkedListData`1<PhysicsBodyId>> <getChangedBodiesGroupResult>5__13; //Field offset: 0x78
		private IEither<Unit, PhysicsLinkedListData`1<PhysicsBodyId>> <getIslandSourcesBodiesGroupResult>5__14; //Field offset: 0x80
		private IEither<Unit, PhysicsLinkedListData`1<PhysicsBodyId>> <getAwakeBodiesGroupResult>5__15; //Field offset: 0x88
		private IEither<Unit, PhysicsLinkedListData`1<PhysicsBodyId>> <getTerrainBodiesGroupResult>5__16; //Field offset: 0x90
		private PhysicsBodyIdType <bakedStaticBodyIdType>5__17; //Field offset: 0x98
		private PhysicsBodyIdType <runtimeStaticBodyIdType>5__18; //Field offset: 0x99
		private PhysicsBodyIdType <runtimeDynamicBodyIdType>5__19; //Field offset: 0x9A
		private object <>u__1; //Field offset: 0xA0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<PhysicsStaticShapesData> _staticShapesSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<StaticBodyData>> _staticBodiesSerializer; //Field offset: 0x18
	private readonly IAsyncSerializer<PhysicsShapesData> _shapesSerializer; //Field offset: 0x20
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<RigidBodyData>> _rigidBodiesSerializer; //Field offset: 0x28
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<ConstraintPointersData>> _constraintPointersSerializer; //Field offset: 0x30
	private readonly IAsyncSerializer<PhysicsConstraintsData> _constraintsSerializer; //Field offset: 0x38
	private readonly IAsyncSerializer<BVHTreeData> _bvhTreeSerializer; //Field offset: 0x40
	private readonly IAsyncSerializer<PhysicsRegularGridData> _regularGridSerializer; //Field offset: 0x48
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<PhysicsBodyId>> _bodyIdLinkedListSerializer; //Field offset: 0x50
	private readonly PhysicsBodyIdTypeSerializer _bodyIdTypeSerializer; //Field offset: 0x58

	public PhysicsDataAsyncSerializer() { }

	public PhysicsDataAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in PhysicsDataSerializationAsyncSettings asyncSettings) { }

	public override void Put(PhysicsData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsData value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__14))]
	public override IAwaiter<IEither`2<Unit, PhysicsData>> TryGetAsync(IBinaryReadStream stream) { }

}

