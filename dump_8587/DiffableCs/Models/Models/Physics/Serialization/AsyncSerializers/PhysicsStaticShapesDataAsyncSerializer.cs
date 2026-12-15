namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsStaticShapesDataAsyncSerializer : IAsyncSerializer<PhysicsStaticShapesData>, ISerializer<PhysicsStaticShapesData>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__9 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, PhysicsStaticShapesData>> <>t__builder; //Field offset: 0x8
		public PhysicsStaticShapesDataAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, PhysicsLinkedListData`1<StaticBoxShapeData>> <getBoxesResult>5__2; //Field offset: 0x20
		private IEither<Unit, PhysicsLinkedListData`1<StaticTriangleShapeData>> <getTrianglesResult>5__3; //Field offset: 0x28
		private IEither<Unit, PhysicsLinkedListData`1<StaticCapsuleShapeData>> <getCapsulesResult>5__4; //Field offset: 0x30
		private IEither<Unit, PhysicsLinkedListData`1<StaticHullShapeData>> <getHullsResult>5__5; //Field offset: 0x38
		private IEither<Unit, PhysicsLinkedListData`1<HullShapeData>> <getHullDataResult>5__6; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<PhysicsLinkedListData`1<StaticBoxShapeData>> _boxesSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<StaticTriangleShapeData>> _trianglesSerializer; //Field offset: 0x18
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<StaticCapsuleShapeData>> _capsulesSerializer; //Field offset: 0x20
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<StaticHullShapeData>> _hullsSerializer; //Field offset: 0x28
	private readonly IAsyncSerializer<PhysicsLinkedListData`1<HullShapeData>> _hullDataSerializer; //Field offset: 0x30

	public PhysicsStaticShapesDataAsyncSerializer() { }

	public PhysicsStaticShapesDataAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in PhysicsStaticShapesDataAsyncSettings asyncSettings) { }

	public override void Put(PhysicsStaticShapesData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsStaticShapesData value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__9))]
	public override IAwaiter<IEither`2<Unit, PhysicsStaticShapesData>> TryGetAsync(IBinaryReadStream stream) { }

}

