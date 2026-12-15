namespace Models.HitBox.Serialization.AsyncSerializers;

public class AnimationClipBlendTreeNodeAsyncSerializer : IAsyncSerializer<AnimationClipBlendTreeNode>, ISerializer<AnimationClipBlendTreeNode>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, AnimationClipBlendTreeNode>> <>t__builder; //Field offset: 0x8
		public AnimationClipBlendTreeNodeAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private object <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<AnimationClip> _animationClipSerializer; //Field offset: 0x10

	public AnimationClipBlendTreeNodeAsyncSerializer() { }

	public AnimationClipBlendTreeNodeAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in BlendTreeNodeAsyncSerializerSettings asyncSettings) { }

	public override void Put(AnimationClipBlendTreeNode value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out AnimationClipBlendTreeNode value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__5))]
	public override IAwaiter<IEither`2<Unit, AnimationClipBlendTreeNode>> TryGetAsync(IBinaryReadStream stream) { }

}

