namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsShapeLinkedListDataAsyncSerializer : IAsyncSerializer<PhysicsShapeLinkedListData`1<T>>, ISerializer<PhysicsShapeLinkedListData`1<T>>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, PhysicsShapeLinkedListData`1<T>>> <>t__builder; //Field offset: 0x0
		public PhysicsShapeLinkedListDataAsyncSerializer<T> <>4__this; //Field offset: 0x0
		public IBinaryReadStream stream; //Field offset: 0x0
		private IEither<Unit, T[]> <getNodesResult>5__2; //Field offset: 0x0
		private IEither<Unit, Int32[]> <getLocalTransformIdsResult>5__3; //Field offset: 0x0
		private IEither<Unit, PhysicsLinkedListLinksData> <getLinksResult>5__4; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<T[]> _nodesSerializer; //Field offset: 0x0
	private readonly IAsyncSerializer<Int32[]> _localTransformIdsSerializer; //Field offset: 0x0
	private readonly IAsyncSerializer<PhysicsLinkedListLinksData> _linksSerializer; //Field offset: 0x0

	public PhysicsShapeLinkedListDataAsyncSerializer`1(ISerializer<T> itemSerializer) { }

	public PhysicsShapeLinkedListDataAsyncSerializer`1(ISerializer<T> itemSerializer, Action<Int32, Action> enqueueAsyncAction, in PhysicsShapeLinkedListDataAsyncSettings asyncSettings) { }

	public override void Put(PhysicsShapeLinkedListData<T> value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out PhysicsShapeLinkedListData<T>& value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__7))]
	public override IAwaiter<IEither`2<Unit, PhysicsShapeLinkedListData`1<T>>> TryGetAsync(IBinaryReadStream stream) { }

}

