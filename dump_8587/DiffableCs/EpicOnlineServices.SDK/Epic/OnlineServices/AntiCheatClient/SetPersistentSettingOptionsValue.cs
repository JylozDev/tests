namespace Epic.OnlineServices.AntiCheatClient;

public struct SetPersistentSettingOptionsValue
{
	private Nullable<Boolean> m_AsBool; //Field offset: 0x0
	private Nullable<Int64> m_AsInt64; //Field offset: 0x8
	private Utf8String m_AsUtf8; //Field offset: 0x18
	private AttributeType m_ValueType; //Field offset: 0x20

	public Nullable<Boolean> AsBool
	{
		 get { } //Length: 13
		 set { } //Length: 11
	}

	public Nullable<Int64> AsInt64
	{
		 get { } //Length: 24
		 set { } //Length: 15
	}

	public Utf8String AsUtf8
	{
		 get { } //Length: 14
		 set { } //Length: 35
	}

	public AttributeType ValueType
	{
		 get { } //Length: 4
	}

	public Nullable<Boolean> get_AsBool() { }

	public Nullable<Int64> get_AsInt64() { }

	public Utf8String get_AsUtf8() { }

	public AttributeType get_ValueType() { }

	public static SetPersistentSettingOptionsValue op_Implicit(Nullable<Boolean> value) { }

	public static SetPersistentSettingOptionsValue op_Implicit(Nullable<Int64> value) { }

	public static SetPersistentSettingOptionsValue op_Implicit(Utf8String value) { }

	public static SetPersistentSettingOptionsValue op_Implicit(string value) { }

	public void set_AsBool(Nullable<Boolean> value) { }

	public void set_AsInt64(Nullable<Int64> value) { }

	public void set_AsUtf8(Utf8String value) { }

}

