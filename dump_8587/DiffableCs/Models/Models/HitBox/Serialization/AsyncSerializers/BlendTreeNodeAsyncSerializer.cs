namespace Models.HitBox.Serialization.AsyncSerializers;

public class BlendTreeNodeAsyncSerializer : IAsyncSerializer<IBlendTreeNode>, ISerializer<IBlendTreeNode>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, IBlendTreeNode>> <>t__builder; //Field offset: 0x8
		public IBinaryReadStream stream; //Field offset: 0x10
		public BlendTreeNodeAsyncSerializer <>4__this; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly Action<Int32, Action> _enqueueAsyncAction; //Field offset: 0x10
	private readonly BlendTreeNodeAsyncSerializerSettings _asyncSettings; //Field offset: 0x18

	public BlendTreeNodeAsyncSerializer() { }

	public BlendTreeNodeAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in BlendTreeNodeAsyncSerializerSettings asyncSettings) { }

	public override void Put(IBlendTreeNode value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out IBlendTreeNode value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__6))]
	public override IAwaiter<IEither`2<Unit, IBlendTreeNode>> TryGetAsync(IBinaryReadStream stream) { }

}

