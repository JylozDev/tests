namespace Utils.FrameStatistic;

public class GridTableDrawer
{
	[CompilerGenerated]
	private struct <>c__DisplayClass22_0
	{
		public MetricAggregation flags; //Field offset: 0x0
		public List<MetricAggregation> list; //Field offset: 0x8

	}

	[CompilerGenerated]
	private struct <DrawTable>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GridTableDrawer <>4__this; //Field offset: 0x28
		public List<MetricBase> metrics; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Initialize>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GridTableDrawer <>4__this; //Field offset: 0x28
		public Transform container; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class MetricRowView
	{
		private readonly Dictionary<MetricAggregation, TextMeshProUGUI> _cells; //Field offset: 0x10

		public MetricRowView(Transform parent, string name, float width, Color color, int fontSize, TMP_FontAsset fontAsset, Material material) { }

		public void AddCell(MetricAggregation type, TextMeshProUGUI textComp) { }

		public void UpdateValues(MetricBase metric) { }

	}

	[Header("Settings")]
	[SerializeField]
	private float _nameColWidth; //Field offset: 0x10
	[SerializeField]
	private float _dataColWidth; //Field offset: 0x14
	[SerializeField]
	private float _rowHeight; //Field offset: 0x18
	[SerializeField]
	private int _fontSize; //Field offset: 0x1C
	[SerializeField]
	private int _headerFontSize; //Field offset: 0x20
	[SerializeField]
	private Color _headerColor; //Field offset: 0x24
	[SerializeField]
	private Color _valueColor; //Field offset: 0x34
	[SerializeField]
	private Color _rowBgColor; //Field offset: 0x44
	[Header("TMP Resources")]
	[SerializeField]
	private TMP_FontAsset _fontAsset; //Field offset: 0x58
	[SerializeField]
	private Material _fontMaterial; //Field offset: 0x60
	private Transform _container; //Field offset: 0x68
	private GameObject _headerRow; //Field offset: 0x70
	private readonly Dictionary<MetricBase, MetricRowView> _rows; //Field offset: 0x78
	private MetricAggregation _lastFrameAggregations; //Field offset: 0x80
	private TMP_FontAsset _currentFontAsset; //Field offset: 0x88
	private Material _currentMaterial; //Field offset: 0x90

	public GridTableDrawer() { }

	[CompilerGenerated]
	internal static void <GetActiveColumns>g__Check|22_0(MetricAggregation f, ref <>c__DisplayClass22_0 unnamed_param_1) { }

	public static GameObject CreatePanel(string name, Transform parent, Color color) { }

	public static GameObject CreateRow(string name, Transform parent, float height = 30) { }

	public static TextMeshProUGUI CreateText(string name, Transform parent, float width, Color color, FontStyles style = 0, int fontSize = 12, TMP_FontAsset fontAsset = null, Material material = null) { }

	[AsyncStateMachine(typeof(<DrawTable>d__20))]
	public void DrawTable(List<MetricBase> metrics) { }

	private List<MetricAggregation> GetActiveColumns(MetricAggregation flags) { }

	[AsyncStateMachine(typeof(<Initialize>d__16))]
	public void Initialize(Transform container) { }

	private void LoadFromDirectReferences() { }

	private Task LoadResourcesAsync() { }

	private void RebuildStructure(List<MetricBase> metrics, MetricAggregation allFlags) { }

	private void SetupLayout() { }

}

