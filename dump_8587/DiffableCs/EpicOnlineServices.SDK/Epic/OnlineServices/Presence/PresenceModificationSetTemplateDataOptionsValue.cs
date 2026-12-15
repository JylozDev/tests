namespace Epic.OnlineServices.Presence;

public struct PresenceModificationSetTemplateDataOptionsValue
{
	private Nullable<Int32> m_AsInt32; //Field offset: 0x0
	private Utf8String m_AsStringId; //Field offset: 0x8
	private PresenceModificationTemplateType m_ValueType; //Field offset: 0x10

	public Nullable<Int32> AsInt32
	{
		 get { } //Length: 13
		 set { } //Length: 11
	}

	public Utf8String AsStringId
	{
		 get { } //Length: 14
		 set { } //Length: 35
	}

	public PresenceModificationTemplateType ValueType
	{
		 get { } //Length: 95
	}

	public Nullable<Int32> get_AsInt32() { }

	public Utf8String get_AsStringId() { }

	public PresenceModificationTemplateType get_ValueType() { }

	public static PresenceModificationSetTemplateDataOptionsValue op_Implicit(Nullable<Int32> value) { }

	public static PresenceModificationSetTemplateDataOptionsValue op_Implicit(Utf8String value) { }

	public static PresenceModificationSetTemplateDataOptionsValue op_Implicit(string value) { }

	public void set_AsInt32(Nullable<Int32> value) { }

	public void set_AsStringId(Utf8String value) { }

}

