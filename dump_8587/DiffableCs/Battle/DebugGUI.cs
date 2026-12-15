//Type is in global namespace

public class DebugGUI : MonoBehaviour
{
	private class AttributeKey
	{
		public MemberInfo memberInfo; //Field offset: 0x10

		public AttributeKey(MemberInfo memberInfo) { }

	}

	private class GraphContainer
	{
		private static Color32[] clearColorArray; //Field offset: 0x0
		public string name; //Field offset: 0x10
		public float max; //Field offset: 0x18
		public float min; //Field offset: 0x1C
		public bool autoScale; //Field offset: 0x20
		public Color color; //Field offset: 0x24
		public int group; //Field offset: 0x34
		private Texture2D tex0; //Field offset: 0x38
		private Texture2D tex1; //Field offset: 0x40
		private bool texFlipFlop; //Field offset: 0x48
		private int currentIndex; //Field offset: 0x4C
		private Single[] values; //Field offset: 0x50

		private static GraphContainer() { }

		public GraphContainer(int width, int height) { }

		public void Clear() { }

		public void DestroyTextures() { }

		public void Draw(Rect rect) { }

		private void DrawLine(Texture2D tex, int x0, int y0, int x1, int y1, Color col) { }

		public float GetValue(int index) { }

		private static int Mod(int n, int m) { }

		public void Push(float val) { }

		private void RegenerateGraph() { }

		public void SetMinMax(float min, float max) { }

	}

	private struct TransientLog
	{
		public string text; //Field offset: 0x0
		public float expiryTime; //Field offset: 0x8

		public TransientLog(string text, float duration) { }

	}

	private static DebugGUI _instance; //Field offset: 0x0
	private const float nextLineHeight = 15; //Field offset: 0x0
	private const float temporaryLogLifetime = 5; //Field offset: 0x0
	private const float minMaxTextHeight = 8; //Field offset: 0x0
	private const int graphWidth = 500; //Field offset: 0x0
	private const int graphHeight = 100; //Field offset: 0x0
	[SerializeField]
	private GameObject ParentGO; //Field offset: 0x20
	[SerializeField]
	private bool drawInBuild; //Field offset: 0x28
	[SerializeField]
	private bool displayGraphs; //Field offset: 0x29
	[SerializeField]
	private bool displayLogs; //Field offset: 0x2A
	[SerializeField]
	private Color backgroundColor; //Field offset: 0x2C
	[Header("Runtime Debugging Only")]
	[SerializeField]
	private List<GraphContainer> graphs; //Field offset: 0x40
	private Dictionary<Object, String> persistentLogs; //Field offset: 0x48
	private Queue<TransientLog> transientLogs; //Field offset: 0x50
	private Dictionary<Object, GraphContainer> graphDictionary; //Field offset: 0x58
	private GUIStyle minMaxTextStyle; //Field offset: 0x60
	private GUIStyle boxStyle; //Field offset: 0x68
	private bool freezeGraphs; //Field offset: 0x70
	private Texture2D boxTexture; //Field offset: 0x78
	private GUIContent labelGuiContent; //Field offset: 0x80
	private float textWidth; //Field offset: 0x88
	private Rect textRect; //Field offset: 0x8C
	private HashSet<Int32> graphGroupBoxesDrawn; //Field offset: 0xA0
	private float graphLabelWidth; //Field offset: 0xA8
	private StringBuilder stringBuilder; //Field offset: 0xB0
	private List<MonoBehaviour> attributeContainers; //Field offset: 0xB8
	private Dictionary<Type, HashSet`1<FieldInfo>> debugGUIPrintFields; //Field offset: 0xC0
	private Dictionary<Type, HashSet`1<PropertyInfo>> debugGUIPrintProperties; //Field offset: 0xC8
	private Dictionary<Type, HashSet`1<FieldInfo>> debugGUIGraphFields; //Field offset: 0xD0
	private Dictionary<Type, HashSet`1<PropertyInfo>> debugGUIGraphProperties; //Field offset: 0xD8
	private Dictionary<Type, Int32> typeInstanceCounts; //Field offset: 0xE0
	private Dictionary<MonoBehaviour, List`1<AttributeKey>> attributeKeys; //Field offset: 0xE8

	private static bool GraphsEnabled
	{
		private get { } //Length: 119
	}

	private static DebugGUI Instance
	{
		private get { } //Length: 420
	}

	private static bool LogsEnabled
	{
		private get { } //Length: 119
	}

	public DebugGUI() { }

	private void Awake() { }

	private void CleanUpDeletedAtributes() { }

	public static void ClearGraph(object key) { }

	public static void ClearPersistent() { }

	private void DrawGraphs() { }

	private void DrawGraphsAtMousePosition(float graphBlockHeight) { }

	private void DrawLabel(string label) { }

	private void DrawLogs() { }

	public static void ForceReinitializeAttributes() { }

	private static bool get_GraphsEnabled() { }

	private static DebugGUI get_Instance() { }

	private static bool get_LogsEnabled() { }

	public static void Graph(object key, float val) { }

	private void InitializeGUIStyles() { }

	private void InstanceClearGraph(object key) { }

	private void InstanceClearPersistent() { }

	private void InstanceCreateGraph(object key) { }

	private void InstanceGraph(object key, float val) { }

	private void InstanceLog(string str) { }

	private void InstanceLogPersistent(object key, object message) { }

	private void InstanceRemoveGraph(object key) { }

	private void InstanceRemovePersistent(object key) { }

	private void InstanceSetGraphProperties(object key, string label, float min, float max, int group, Color color, bool autoScale) { }

	public static void Log(object message) { }

	public static void LogPersistent(object key, object message) { }

	private void OnDestroy() { }

	private void OnGUI() { }

	private void RegisterAttributes() { }

	public static void RemoveGraph(object key) { }

	public static void RemovePersistent(object key) { }

	public static void SetGraphProperties(object key, string label, float min, float max, int group, Color color, bool autoScale) { }

	private void Update() { }

}

