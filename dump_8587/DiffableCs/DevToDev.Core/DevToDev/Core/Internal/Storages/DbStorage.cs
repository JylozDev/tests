namespace DevToDev.Core.Internal.Storages;

internal sealed class DbStorage : IStorage, IReleasable
{
	[CompilerGenerated]
	private struct <Initialize>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string appKey; //Field offset: 0x20
		public DbStorage <>4__this; //Field offset: 0x28
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IDatabase database; //Field offset: 0x10
	private IMigrator migrator; //Field offset: 0x18
	private IStorageSettings storageSettings; //Field offset: 0x20
	private string applicationKey; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; //Field offset: 0x30

	public private override bool IsInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public DbStorage(IDatabase database, IMigrator migrator, IStorageSettings storageSettings) { }

	public override IRepository<TModel> CreateRepository(string tableName) { }

	[CompilerGenerated]
	public override bool get_IsInitialized() { }

	public override string GetSdkFolderPath() { }

	[AsyncStateMachine(typeof(<Initialize>d__11))]
	public override Task Initialize(string appKey) { }

	public override void Release() { }

	[CompilerGenerated]
	private void set_IsInitialized(bool value) { }

}

