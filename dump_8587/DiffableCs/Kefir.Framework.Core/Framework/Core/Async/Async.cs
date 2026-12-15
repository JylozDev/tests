namespace Framework.Core.Async;

public static class Async
{
	[CompilerGenerated]
	private struct <AttemptWhile>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 0, 0})]
		public AsyncBuilder<IEither`2<IEnumerable`1<TLeft>, TRight>> <>t__builder; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 0, 0})]
		public Func<IAwaiter`1<IEither`2<TLeft, TRight>>> awaiter; //Field offset: 0x0
		public Func<Boolean> condition; //Field offset: 0x0
		private List<TLeft> <list>5__2; //Field offset: 0x0
		private object <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<AttemptWhile>d__0`2))]
	[NullableContext(1)]
	public static IAwaiter<IEither`2<IEnumerable`1<TLeft>, TRight>> AttemptWhile(Func<IAwaiter`1<IEither`2<TLeft, TRight>>> awaiter, Func<Boolean> condition) { }

}

