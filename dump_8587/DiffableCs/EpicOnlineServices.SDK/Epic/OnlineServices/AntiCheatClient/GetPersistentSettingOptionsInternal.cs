namespace Epic.OnlineServices.AntiCheatClient;

internal struct GetPersistentSettingOptionsInternal : ISettable<GetPersistentSettingOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private AntiCheatClientPersistentSetting m_Setting; //Field offset: 0x4
	private uint m_OutValueStringBufferLength; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref GetPersistentSettingOptions other) { }

}

