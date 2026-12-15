namespace Game.Global.PlayerPrefsFile;

public static class FileStorageRules
{
	[CompilerGenerated]
	private struct <DeserializeFromStorage>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public ValueFileStorage storage; //Field offset: 0x20
		public ISerializedModel serializedModel; //Field offset: 0x28
		private TaskAwaiter<IEither`2<Exception, IValue>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	private static void Delete(ISerializedModel serializedModel, ValueFileStorage storage) { }

	[AsyncStateMachine(typeof(<DeserializeFromStorage>d__0))]
	public static Task<Boolean> DeserializeFromStorage(ISerializedModel serializedModel, ValueFileStorage storage) { }

}

