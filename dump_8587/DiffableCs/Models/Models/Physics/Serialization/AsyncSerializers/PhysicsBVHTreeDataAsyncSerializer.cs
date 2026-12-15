namespace Models.Physics.Serialization.AsyncSerializers;

public class PhysicsBVHTreeDataAsyncSerializer : IAsyncSerializer<BVHTreeData>, ISerializer<BVHTreeData>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, BVHTreeData>> <>t__builder; //Field offset: 0x8
		public PhysicsBVHTreeDataAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<BVHTreeNode[]> _nodesSerializer; //Field offset: 0x10

	public PhysicsBVHTreeDataAsyncSerializer() { }

	public PhysicsBVHTreeDataAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in ArrayAsyncSerializerSettings nodesAsyncSettings) { }

	public override void Put(BVHTreeData value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out BVHTreeData value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__5))]
	public override IAwaiter<IEither`2<Unit, BVHTreeData>> TryGetAsync(IBinaryReadStream stream) { }

}

