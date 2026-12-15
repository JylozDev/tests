namespace Models.Models.InitSteps;

public class InitStepsModel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public InitStepsModel <>4__this; //Field offset: 0x10
		public Action action; //Field offset: 0x18
		public Awaiter<Unit> wrappedAwaiter; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal void <AddStepAndWait>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public InitStepsModel <>4__this; //Field offset: 0x0
		public Func<T> action; //Field offset: 0x0
		public Awaiter<T> wrappedAwaiter; //Field offset: 0x0

		public <>c__DisplayClass3_0`1() { }

		internal void <AddStepAndWait>b__0() { }

	}

	private readonly Queue<InitStep> _steps; //Field offset: 0x10

	public InitStepsModel() { }

	public void AddStep(int score, Action action) { }

	public IAwaiter<Unit> AddStepAndWait(int score, Action action) { }

	public IAwaiter<T> AddStepAndWait(int score, Func<T> action) { }

	private void AsyncDo(Func<T> action, IDeferred<T> deferred) { }

	private void Do(Action action, IDeferred<Unit> deferred) { }

	public bool TryDequeueStep(out InitStep step) { }

}

