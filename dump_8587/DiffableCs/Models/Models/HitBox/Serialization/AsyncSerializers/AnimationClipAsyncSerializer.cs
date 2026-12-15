namespace Models.HitBox.Serialization.AsyncSerializers;

public class AnimationClipAsyncSerializer : IAsyncSerializer<AnimationClip>, ISerializer<AnimationClip>
{
	[CompilerGenerated]
	private struct <TryGetAsync>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, AnimationClip>> <>t__builder; //Field offset: 0x8
		public AnimationClipAsyncSerializer <>4__this; //Field offset: 0x10
		public IBinaryReadStream stream; //Field offset: 0x18
		private IEither<Unit, AnimationClipFrame[]> <getFramesResult>5__2; //Field offset: 0x20
		private IEither<Unit, Single[]> <getNormalizedTimeResult>5__3; //Field offset: 0x28
		private IEither<Unit, Single[]> <getIntervalInvLengthsResult>5__4; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IAsyncSerializer<AnimationClipFrame[]> _framesSerializer; //Field offset: 0x10
	private readonly IAsyncSerializer<Single[]> _floatArraySerializer; //Field offset: 0x18

	public AnimationClipAsyncSerializer() { }

	public AnimationClipAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, in BlendTreeNodeAsyncSerializerSettings asyncSettings) { }

	public override void Put(AnimationClip value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out AnimationClip value) { }

	[AsyncStateMachine(typeof(<TryGetAsync>d__6))]
	public override IAwaiter<IEither`2<Unit, AnimationClip>> TryGetAsync(IBinaryReadStream stream) { }

}

