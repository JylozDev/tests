namespace DevToDev.Core.External.Modules.Logging;

internal interface ILoggingModule
{

	public ELogLevel LogLevel
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public ELogLevel get_LogLevel() { }

	public void set_LogLevel(ELogLevel value) { }

}

