namespace Models.References.Colliders.Serialization.AsyncSerializers;

public class CollidersDescriptionAsyncSerializer : IAsyncSerializer<CollidersDescription>, ISerializer<CollidersDescription>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, CollidersDescription>> <>t__builder; //Field offset: 0x8
		public CollidersDescriptionAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, BoxColliderDescription[]> <getBoxesResult>5__2; //Field offset: 0x20
		private IEither<Unit, TriangleColliderDescription[]> <getTrianglesResult>5__3; //Field offset: 0x28
		private IEither<Unit, CapsuleColliderDescription[]> <getCapsulesResult>5__4; //Field offset: 0x30
		private IEither<Unit, HullColliderDescription[]> <getHullsResult>5__5; //Field offset: 0x38
		private IEither<Unit, HullShapeData[]> <getHullDataResult>5__6; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly ISerializer<BoxColliderDescription> _boxSerializer; //Field offset: 0x0
	private static readonly ISerializer<TriangleColliderDescription> _triangleSerializer; //Field offset: 0x8
	private static readonly ISerializer<CapsuleColliderDescription> _capsuleSerializer; //Field offset: 0x10
	private static readonly ISerializer<HullColliderDescription> _hullSerializer; //Field offset: 0x18
	private static readonly ISerializer<HullShapeData> _hullDataItemSerializer; //Field offset: 0x20
	private readonly IAsyncSerializer<BoxColliderDescription[]> _boxesSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<TriangleColliderDescription[]> _trianglesSerializer; //Field offset: 0x18
	private readonly IAsyncSerializer<CapsuleColliderDescription[]> _capsulesSerializer; //Field offset: 0x20
	private readonly IAsyncSerializer<HullColliderDescription[]> _hullsSerializer; //Field offset: 0x28
	private readonly IAsyncSerializer<HullShapeData[]> _hullDataSerializer; //Field offset: 0x30

	private static CollidersDescriptionAsyncSerializer() { }

	public CollidersDescriptionAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in CollidersDescriptionAsyncSettings asyncSettings) { }

	public override void Put(CollidersDescription value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out CollidersDescription value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__13))]
	public override IAwaiter<IEither`2<Unit, CollidersDescription>> TryGetAsync(IBinaryReadStream stream) { }

}

