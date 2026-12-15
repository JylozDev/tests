namespace Epic.OnlineServices.Stats;

internal struct StatInternal : IGettable<Stat>
{
	private int m_ApiVersion; //Field offset: 0x0
	private IntPtr m_Name; //Field offset: 0x8
	private long m_StartTime; //Field offset: 0x10
	private long m_EndTime; //Field offset: 0x18
	private int m_Value; //Field offset: 0x20

	public override void Get(out Stat other) { }

}

