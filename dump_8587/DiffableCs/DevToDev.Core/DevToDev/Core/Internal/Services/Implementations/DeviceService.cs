namespace DevToDev.Core.Internal.Services.Implementations;

internal class DeviceService : IDeviceService, IReleasable
{
	[CompilerGenerated]
	private struct <GetDisplayInfo>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<DisplayInfo> <>t__builder; //Field offset: 0x8
		public DeviceService <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<DisplayInfo> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private IStateManager stateManager; //Field offset: 0x10
	private IRepository<DeviceIdentifiersEntry> deviceIdentifiersRepository; //Field offset: 0x18
	private IPlatform platform; //Field offset: 0x20
	private IRepository<SdkToolsEntry> sdkToolsRepository; //Field offset: 0x28

	public DeviceService(IStateManager stateManager, IRepository<DeviceIdentifiersEntry> deviceIdentifiersRepository, IPlatform platform, ICoppaManager coppaManager, IRepository<SdkToolsEntry> sdkToolsRepository) { }

	public override SdkVersions CheckSdkVersionChanges() { }

	public override void CoppaControlEnable() { }

	public override string GetDeviceId() { }

	public override DeviceInfo GetDeviceInfo() { }

	[AsyncStateMachine(typeof(<GetDisplayInfo>d__10))]
	public override Task<DisplayInfo> GetDisplayInfo() { }

	public override string GetUuid() { }

	public override void Release() { }

	public override bool TryUpdateDeviceId() { }

}

