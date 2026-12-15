namespace Epic.OnlineServices.RTC;

internal struct OptionInternal : IGettable<Option>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Key; //Field offset: 0x8
	private IntPtr m_Value; //Field offset: 0x10

	public override void Get(out Option other) { }

}

