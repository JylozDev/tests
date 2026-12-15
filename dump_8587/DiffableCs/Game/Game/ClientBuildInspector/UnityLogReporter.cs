namespace Game.ClientBuildInspector;

public class UnityLogReporter : IClientBuildInspectorReporter
{
	private const long _maxLogBytes = 5242880; //Field offset: 0x0

	public override string Title
	{
		 get { } //Length: 44
	}

	public UnityLogReporter() { }

	public override string get_Title() { }

	public override void Report(StringBuilder report) { }

	private static void ReportLog(StringBuilder report, string path) { }

}

