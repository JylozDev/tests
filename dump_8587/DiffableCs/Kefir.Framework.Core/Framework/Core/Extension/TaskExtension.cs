namespace Framework.Core.Extension;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class TaskExtension
{
	[CompilerGenerated]
	private struct <<WaitAsync>g__WaitWithCancellationTokenAsync|7_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		[Nullable(0)]
		public Task<T> task; //Field offset: 0x0
		private CancellationTokenRegistration <>7__wrap1; //Field offset: 0x0
		[Nullable(0)]
		private object <>7__wrap2; //Field offset: 0x0
		private int <>7__wrap3; //Field offset: 0x0
		[Nullable(0)]
		private Task <cancelTask>5__5; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x0
		private ValueTaskAwaiter <>u__2; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<T> <>u__3; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <<WaitAsync>g__WaitWithTimeoutAsync|6_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public TimeSpan timeout; //Field offset: 0x0
		[Nullable(0)]
		public Task<T> task; //Field offset: 0x0
		[Nullable(0)]
		private CancellationTokenSource <cancellationTokenSource>5__2; //Field offset: 0x0
		[Nullable(0)]
		private Task <timeoutTask>5__3; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<T> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Task, AggregateException> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal AggregateException <Forget>b__0_0(Task task) { }

	}

	[CompilerGenerated]
	private sealed class <>c__1
	{
		[Nullable(0)]
		public static readonly <>c__1<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action<Task`1<T>> <>9__1_0; //Field offset: 0x0

		private static <>c__1`1() { }

		public <>c__1`1() { }

		[NullableContext(0)]
		internal void <ForgetAndDispose>b__1_0(Task<T> task) { }

	}

	[CompilerGenerated]
	private sealed class <>c__7
	{
		[Nullable(0)]
		public static readonly <>c__7<T, TPolicy> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action<Object> <>9__7_1; //Field offset: 0x0

		private static <>c__7`2() { }

		public <>c__7`2() { }

		[NullableContext(0)]
		internal void <WaitAsync>b__7_1(object state) { }

	}

	[IsReadOnly]
	[NullableContext(0)]
	private struct ForgetAndDisposePolicy : IForgetPolicy<T>
	{

		[NullableContext(1)]
		public override void Forget(Task<T> task) { }

	}

	[IsReadOnly]
	[NullableContext(0)]
	private struct ForgetPolicy : IForgetPolicy<T>
	{

		[NullableContext(1)]
		public override void Forget(Task<T> task) { }

	}

	private interface IForgetPolicy
	{

		public void Forget(Task<T> task) { }

	}


	[AsyncStateMachine(typeof(<<WaitAsync>g__WaitWithCancellationTokenAsync|7_0>d`2))]
	[CompilerGenerated]
	internal static Task<T> <WaitAsync>g__WaitWithCancellationTokenAsync|7_0(Task<T> task, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<<WaitAsync>g__WaitWithTimeoutAsync|6_0>d`2))]
	[CompilerGenerated]
	internal static Task<T> <WaitAsync>g__WaitWithTimeoutAsync|6_0(Task<T> task, TimeSpan timeout) { }

	[Extension]
	public static void Forget(Task task) { }

	[Extension]
	public static void ForgetAndDispose(Task<T> task) { }

	[Extension]
	public static Task<T> WaitAsync(Task<T> task, TimeSpan timeout) { }

	[Extension]
	public static Task<T> WaitAsync(Task<T> task, CancellationToken cancellationToken) { }

	private static Task<T> WaitAsync(Task<T> task, TimeSpan timeout) { }

	private static Task<T> WaitAsync(Task<T> task, CancellationToken cancellationToken) { }

	[Extension]
	public static Task<T> WaitOrDisposeAsync(Task<T> task, TimeSpan timeout) { }

	[Extension]
	public static Task<T> WaitOrDisposeAsync(Task<T> task, CancellationToken cancellationToken) { }

}

