namespace Models.Models.Content.Parsers;

public static class AnimationsBytes
{
	[CompilerGenerated]
	private struct <TryParseAsync>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncBuilder<IEither`2<Unit, Dictionary`2<Int32, AnimationBlendTree>>> <>t__builder; //Field offset: 0x8
		public Byte[] bytes; //Field offset: 0x10
		public Action<Int32, Action> enqueueAsyncAction; //Field offset: 0x18
		public BlendTreeNodeAsyncSerializerSettings asyncSettings; //Field offset: 0x20
		private object <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public static readonly TryParse<Dictionary`2<Int32, AnimationBlendTree>> TryParseDelegate; //Field offset: 0x0

	private static AnimationsBytes() { }

	private static IAsyncSerializer<KeyValuePair`2<Int32, AnimationBlendTree>[]> BuildAnimationsAsyncSerializer(Action<Int32, Action> enqueueAsyncAction, BlendTreeNodeAsyncSerializerSettings asyncSettings) { }

	private static ISerializer<KeyValuePair`2<Int32, AnimationBlendTree>[]> BuildAnimationsSerializer() { }

	public static Byte[] ToByteArray(Dictionary<Int32, AnimationBlendTree> animations) { }

	public static bool TryParse(Byte[] bytes, out Dictionary<Int32, AnimationBlendTree>& animations) { }

	[AsyncStateMachine(typeof(<TryParseAsync>d__2))]
	public static IAwaiter<IEither`2<Unit, Dictionary`2<Int32, AnimationBlendTree>>> TryParseAsync(Action<Int32, Action> enqueueAsyncAction, Byte[] bytes, BlendTreeNodeAsyncSerializerSettings asyncSettings) { }

}

