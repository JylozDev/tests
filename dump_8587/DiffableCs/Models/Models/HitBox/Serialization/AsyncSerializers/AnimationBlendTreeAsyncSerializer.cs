namespace Models.HitBox.Serialization.AsyncSerializers;

public class AnimationBlendTreeAsyncSerializer : IAsyncSerializer<AnimationBlendTree>, ISerializer<AnimationBlendTree>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, AnimationBlendTree>> <>t__builder; //Field offset: 0x8
		public AnimationBlendTreeAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, IBlendTreeNode> <getNodeResult>5__2; //Field offset: 0x20
		private IEither<Unit, BlendTreeArg[]> <getArgsResult>5__3; //Field offset: 0x28
		private BlendTreeMotionTime <motionTime>5__4; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<IBlendTreeNode> _nodeSerializer; //Field offset: 0x10
	private readonly ISerializer<BlendTreeMotionTime> _motionTimeSerializer; //Field offset: 0x18
	private readonly ArrayAsyncSerializer<BlendTreeArg> _argsSerializer; //Field offset: 0x20

	public AnimationBlendTreeAsyncSerializer() { }

	public AnimationBlendTreeAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in BlendTreeNodeAsyncSerializerSettings asyncSettings) { }

	public override void Put(AnimationBlendTree value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out AnimationBlendTree value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__7))]
	public override IAwaiter<IEither`2<Unit, AnimationBlendTree>> TryGetAsync(IBinaryReadStream stream) { }

}

