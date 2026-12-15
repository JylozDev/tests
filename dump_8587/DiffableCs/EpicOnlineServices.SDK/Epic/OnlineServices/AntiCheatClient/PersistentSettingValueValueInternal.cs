namespace Epic.OnlineServices.AntiCheatClient;

internal struct PersistentSettingValueValueInternal : IGettable<PersistentSettingValueValue, AttributeType>
{
	private int m_AsBool; //Field offset: 0x0
	private long m_AsInt64; //Field offset: 0x0
	private IntPtr m_AsUtf8; //Field offset: 0x0

	public override void Get(out PersistentSettingValueValue other, AttributeType enumValue, Nullable<Int32> arrayLength) { }

}

