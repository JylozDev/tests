namespace Utils.FrameStatistic;

public class LogTableDrawer
{
	[Header("Console Logging Settings")]
	public bool logToConsole; //Field offset: 0x10
	public Color logColor; //Field offset: 0x14
	public bool showTimestamp; //Field offset: 0x24
	public string timestampFormat; //Field offset: 0x28
	public string separator; //Field offset: 0x30
	public string measurementPrefix; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private bool logToFile; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private string logFileName; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private bool appendToFile; //Field offset: 0x50
	private int _measurementCounter; //Field offset: 0x54
	private string _logFilePath; //Field offset: 0x58
	private List<String> _sessionLogs; //Field offset: 0x60
	private bool _sessionStarted; //Field offset: 0x68

	public LogTableDrawer() { }

	public void DeleteLogFile() { }

	private string FormatMetricsMessage(List<MetricBase> metrics) { }

	private string GetAggregationDisplayName(MetricAggregation aggregation) { }

	public void Initialize() { }

	private void InitializeFileLogging() { }

	public void LogMetrics(List<MetricBase> metrics) { }

	public void OpenLogFolder(string filePath = null) { }

	public void SaveLogsToFile() { }

	private void StartSession() { }

	private void WriteToFile(string message) { }

}

