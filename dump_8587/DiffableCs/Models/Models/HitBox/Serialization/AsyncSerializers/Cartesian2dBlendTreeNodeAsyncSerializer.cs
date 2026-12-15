namespace Models.HitBox.Serialization.AsyncSerializers;

public class Cartesian2dBlendTreeNodeAsyncSerializer : IAsyncSerializer<Cartesian2dBlendTreeNode>, ISerializer<Cartesian2dBlendTreeNode>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, Cartesian2dBlendTreeNode>> <>t__builder; //Field offset: 0x8
		public Cartesian2dBlendTreeNodeAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, IBlendTreeNode[]> <getNodesResult>5__2; //Field offset: 0x20
		private IEither<Unit, Single[]> <getPointsResult>5__3; //Field offset: 0x28
		private IEither<Unit, Single[]> <getOffsetsDataResult>5__4; //Field offset: 0x30
		private int <arg0>5__5; //Field offset: 0x38
		private float <arg0MinValue>5__6; //Field offset: 0x3C
		private float <arg0MaxValue>5__7; //Field offset: 0x40
		private int <arg1>5__8; //Field offset: 0x44
		private float <arg1MinValue>5__9; //Field offset: 0x48
		private float <arg1MaxValue>5__10; //Field offset: 0x4C
		private object <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<IBlendTreeNode[]> _nodesSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<Single[]> _floatArraySerializer; //Field offset: 0x18

	public Cartesian2dBlendTreeNodeAsyncSerializer() { }

	public Cartesian2dBlendTreeNodeAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in BlendTreeNodeAsyncSerializerSettings asyncSettings) { }

	public override void Put(Cartesian2dBlendTreeNode value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out Cartesian2dBlendTreeNode value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__6))]
	public override IAwaiter<IEither`2<Unit, Cartesian2dBlendTreeNode>> TryGetAsync(IBinaryReadStream stream) { }

}

