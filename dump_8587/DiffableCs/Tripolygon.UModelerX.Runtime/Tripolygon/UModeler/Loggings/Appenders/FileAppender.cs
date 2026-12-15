namespace Tripolygon.UModeler.Loggings.Appenders;

public sealed class FileAppender : ILogAppender
{
	private readonly string projectPath; //Field offset: 0x10
	private readonly string fileName; //Field offset: 0x18
	[CompilerGenerated]
	private UMLogLevel <Level>k__BackingField; //Field offset: 0x20

	public UMLogLevel Level
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public FileAppender(string projectPath, string fileName) { }

	[CompilerGenerated]
	public UMLogLevel get_Level() { }

	private void PrintExceptionInfo(UMLogInfo logInfo, AppendContext appendContext, string projectPath) { }

	private void PrintLogInfo(UMLogInfo logInfo, AppendContext appendContext) { }

	[CompilerGenerated]
	public void set_Level(UMLogLevel value) { }

	private override void Tripolygon.UModeler.Loggings.ILogAppender.Append(UMLogInfo logInfo, AppendContext appendContext) { }

}

