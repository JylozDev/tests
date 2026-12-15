namespace Epic.OnlineServices.Metrics;

public struct BeginPlayerSessionOptionsAccountId
{
	private EpicAccountId m_Epic; //Field offset: 0x0
	private Utf8String m_External; //Field offset: 0x8
	private MetricsAccountIdType m_AccountIdType; //Field offset: 0x10

	public MetricsAccountIdType AccountIdType
	{
		 get { } //Length: 95
	}

	public EpicAccountId Epic
	{
		 get { } //Length: 13
		 set { } //Length: 30
	}

	public Utf8String External
	{
		 get { } //Length: 14
		 set { } //Length: 35
	}

	public MetricsAccountIdType get_AccountIdType() { }

	public EpicAccountId get_Epic() { }

	public Utf8String get_External() { }

	public static BeginPlayerSessionOptionsAccountId op_Implicit(EpicAccountId value) { }

	public static BeginPlayerSessionOptionsAccountId op_Implicit(Utf8String value) { }

	public static BeginPlayerSessionOptionsAccountId op_Implicit(string value) { }

	public void set_Epic(EpicAccountId value) { }

	public void set_External(Utf8String value) { }

}

