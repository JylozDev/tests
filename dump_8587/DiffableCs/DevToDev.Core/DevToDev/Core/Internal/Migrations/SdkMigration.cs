namespace DevToDev.Core.Internal.Migrations;

internal class SdkMigration : ISdkMigration, IReleasable
{
	[CompilerGenerated]
	private struct <TryMigrateSdk>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string appKey; //Field offset: 0x20
		public SdkMigration <>4__this; //Field offset: 0x28
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30
		private TaskAwaiter<DeviceMigrationData> <>u__2; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private ISdkMigrationReader sdkMigrationReader; //Field offset: 0x10
	private ISdkMigrationWriter sdkMigrationWriter; //Field offset: 0x18

	public SdkMigration(ISdkMigrationReader sdkMigrationReader, ISdkMigrationWriter sdkMigrationWriter) { }

	public override void Release() { }

	[AsyncStateMachine(typeof(<TryMigrateSdk>d__4))]
	public override Task TryMigrateSdk(string appKey) { }

}

