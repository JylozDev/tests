namespace Epic.OnlineServices.AntiCheatClient;

internal struct SetPersistentSettingOptionsInternal : ISettable<SetPersistentSettingOptions>, IDisposable
{
	private int m_ApiVersion; //Field offset: 0x0
	private AntiCheatClientPersistentSetting m_Setting; //Field offset: 0x4
	private AttributeType m_ValueType; //Field offset: 0x8
	private SetPersistentSettingOptionsValueInternal m_Value; //Field offset: 0x10

	public override void Dispose() { }

	public override void Set(ref SetPersistentSettingOptions other) { }

}

