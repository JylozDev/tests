namespace Models.HitBox.Serialization.AsyncSerializers;

public class Linear1dBlendTreeNodeAsyncSerializer : IAsyncSerializer<Linear1dBlendTreeNode>, ISerializer<Linear1dBlendTreeNode>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, Linear1dBlendTreeNode>> <>t__builder; //Field offset: 0x8
		public Linear1dBlendTreeNodeAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, IBlendTreeNode[]> <getNodesResult>5__2; //Field offset: 0x20
		private IEither<Unit, Single[]> <getWeightsResult>5__3; //Field offset: 0x28
		private IEither<Unit, Single[]> <getIntervalInvLengthsResult>5__4; //Field offset: 0x30
		private int <arg0>5__5; //Field offset: 0x38
		private float <arg0MinValue>5__6; //Field offset: 0x3C
		private float <arg0MaxValue>5__7; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<IBlendTreeNode[]> _nodesSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<Single[]> _floatArraySerializer; //Field offset: 0x18

	public Linear1dBlendTreeNodeAsyncSerializer() { }

	public Linear1dBlendTreeNodeAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in BlendTreeNodeAsyncSerializerSettings asyncSettings) { }

	public override void Put(Linear1dBlendTreeNode value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out Linear1dBlendTreeNode value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__6))]
	public override IAwaiter<IEither`2<Unit, Linear1dBlendTreeNode>> TryGetAsync(IBinaryReadStream stream) { }

}

