namespace AK.Wwise.Unity.Logging;

public class WwiseLoggerSettings : ScriptableObject
{
	private static WwiseLoggerSettings _instance; //Field offset: 0x0
	private static string path; //Field offset: 0x8
	[SerializeField]
	private LogLevel m_logLevel; //Field offset: 0x18

	public static WwiseLoggerSettings Instance
	{
		 get { } //Length: 424
	}

	public LogLevel LogLevel
	{
		 get { } //Length: 4
		 set { } //Length: 84
	}

	private static string WwiseResources
	{
		private get { } //Length: 133
	}

	private static WwiseLoggerSettings() { }

	public WwiseLoggerSettings() { }

	public static WwiseLoggerSettings get_Instance() { }

	public LogLevel get_LogLevel() { }

	private static string get_WwiseResources() { }

	public void set_LogLevel(LogLevel value) { }

}

