namespace Utils.FrameStatistic;

public class FrameStatistic : MonoBehaviour
{
	[Header("Global Settings")]
	[SerializeField]
	private float _uiRefreshRate; //Field offset: 0x20
	[SerializeReference]
	private List<MetricBase> _metrics; //Field offset: 0x28
	[Header("Table Drawer Settings")]
	[SerializeField]
	private GridTableDrawer _drawer; //Field offset: 0x30
	[Header("Log Drawer Settings")]
	[SerializeField]
	private LogTableDrawer _logDrawer; //Field offset: 0x38
	private float _uiTimer; //Field offset: 0x40
	private RectTransform _tableContainer; //Field offset: 0x48
	private Key _logMetricsKey; //Field offset: 0x50
	private Key _saveLogsKey; //Field offset: 0x54

	public FrameStatistic() { }

	[ContextMenu("Add FPS Metric")]
	private void AddFPS() { }

	[ContextMenu("Add: GC Bytes")]
	private void AddGc() { }

	[ContextMenu("Add: GC Count")]
	private void AddGcCount() { }

	[ContextMenu("Add: GPU Time")]
	private void AddGpu() { }

	[ContextMenu("Add: CPU Main Thread")]
	private void AddMain() { }

	[ContextMenu("Add: CPU Render Thread")]
	private void AddRender() { }

	[ContextMenu("Add: Total Frame Time")]
	private void AddTotal() { }

	[ContextMenu("Delete Log File")]
	public void DeleteLogFile() { }

	private void HandleHotkeys() { }

	[ContextMenu("Log Current Metrics")]
	public void LogCurrentMetrics() { }

	private void OnDestroy() { }

	[ContextMenu("Open log Folder")]
	public void OpenLogFolder() { }

	[ContextMenu("Save logs in File")]
	public void SafeMetricsLogsToFile() { }

	private void Start() { }

	public void Toggle() { }

	private void Update() { }

}

