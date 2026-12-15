namespace Epic.OnlineServices.AntiCheatClient;

internal struct PersistentSettingValueInternal : IGettable<PersistentSettingValue>
{
	private AttributeType m_ValueType; //Field offset: 0x0
	private int m_IsDefaultValue; //Field offset: 0x4
	private PersistentSettingValueValueInternal m_Value; //Field offset: 0x8

	public override void Get(out PersistentSettingValue other) { }

}

