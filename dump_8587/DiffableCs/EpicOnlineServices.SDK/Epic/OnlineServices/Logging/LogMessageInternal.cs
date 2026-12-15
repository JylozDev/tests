namespace Epic.OnlineServices.Logging;

internal struct LogMessageInternal : IGettable<LogMessage>
{
	private IntPtr m_Category; //Field offset: 0x0
	private IntPtr m_Message; //Field offset: 0x8
	private LogLevel m_Level; //Field offset: 0x10

	public override void Get(out LogMessage other) { }

}

