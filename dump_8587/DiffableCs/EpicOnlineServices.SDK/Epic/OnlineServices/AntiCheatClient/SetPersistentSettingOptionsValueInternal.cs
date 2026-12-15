namespace Epic.OnlineServices.AntiCheatClient;

internal struct SetPersistentSettingOptionsValueInternal : ISettable<SetPersistentSettingOptionsValue>, IDisposable
{
	private int m_AsBool; //Field offset: 0x0
	private long m_AsInt64; //Field offset: 0x0
	private IntPtr m_AsUtf8; //Field offset: 0x0

	public override void Dispose() { }

	public override void Set(ref SetPersistentSettingOptionsValue other) { }

}

