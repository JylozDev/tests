namespace Tripolygon.UModeler.Loggings;

public sealed class AppendExceptionEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly ILogAppender <Appender>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly UMLogInfo <LogInfo>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Exception <Exception>k__BackingField; //Field offset: 0x58

	public ILogAppender Appender
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Exception Exception
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UMLogInfo LogInfo
	{
		[CompilerGenerated]
		 get { } //Length: 35
	}

	public AppendExceptionEventArgs(ILogAppender appender, UMLogInfo logInfo, Exception exception) { }

	[CompilerGenerated]
	public ILogAppender get_Appender() { }

	[CompilerGenerated]
	public Exception get_Exception() { }

	[CompilerGenerated]
	public UMLogInfo get_LogInfo() { }

}

