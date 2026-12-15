namespace Framework.Core.File;

[Nullable(0)]
[NullableContext(1)]
public class File : IFile
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IDeferred<Byte[]> deferred; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		[Nullable(0)]
		public Byte[] bytes; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass3_1() { }

		internal void <LoadFile>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_2
	{
		[Nullable(0)]
		public Exception exception; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass3_0 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass3_2() { }

		internal void <LoadFile>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public IDeferred<Unit> deferred; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <SaveFile>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_1
	{
		[Nullable(0)]
		public Exception exception; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass5_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass5_1() { }

		internal void <SaveFile>b__1() { }

	}

	[CompilerGenerated]
	private struct <LoadFile>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public IDeferred<Byte[]> deferred; //Field offset: 0x28
		[Nullable(0)]
		public string filePath; //Field offset: 0x30
		[Nullable(0)]
		private <>c__DisplayClass3_1 <>8__1; //Field offset: 0x38
		[Nullable(0)]
		public File <>4__this; //Field offset: 0x40
		[Nullable(0)]
		private <>c__DisplayClass3_0 <>8__2; //Field offset: 0x48
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Byte[]> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SaveFile>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDeferred<Unit> deferred; //Field offset: 0x28
		[Nullable(0)]
		public string filePath; //Field offset: 0x30
		[Nullable(0)]
		public Byte[] bytes; //Field offset: 0x38
		[Nullable(0)]
		public File <>4__this; //Field offset: 0x40
		[Nullable(0)]
		private <>c__DisplayClass5_0 <>8__1; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly IActionQueue _queue; //Field offset: 0x10

	public File(IActionQueue queue) { }

	public override void Delete(string filePath) { }

	private void Enqueue(Action command) { }

	public override bool Exists(string filePath) { }

	public override IAwaiter<Byte[]> Load(string filePath) { }

	[AsyncStateMachine(typeof(<LoadFile>d__3))]
	private void LoadFile(string filePath, IDeferred<Byte[]> deferred) { }

	public override IAwaiter<Unit> Save(string filePath, Byte[] bytes) { }

	[AsyncStateMachine(typeof(<SaveFile>d__5))]
	private void SaveFile(string filePath, Byte[] bytes, IDeferred<Unit> deferred) { }

}

