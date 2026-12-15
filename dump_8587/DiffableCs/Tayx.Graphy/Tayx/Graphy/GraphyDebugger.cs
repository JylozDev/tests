namespace Tayx.Graphy;

public class GraphyDebugger : G_Singleton<GraphyDebugger>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<DebugPacket> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CheckDebugPackets>b__24_0(DebugPacket packet) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public int packetId; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal bool <GetFirstDebugPacketWithId>b__0(DebugPacket x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public int packetId; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal bool <GetAllDebugPacketsWithId>b__0(DebugPacket x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public int packetId; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal bool <RemoveAllDebugPacketsWithId>b__0(DebugPacket x) { }

	}

	internal enum ConditionEvaluation : int
	{
		All_conditions_must_be_met = 0,
		Only_one_condition_has_to_be_met = 1,
	}

	internal enum DebugComparer : int
	{
		Less_than = 0,
		Equals_or_less_than = 1,
		Equals = 2,
		Equals_or_greater_than = 3,
		Greater_than = 4,
	}

	internal struct DebugCondition
	{
		[Tooltip("Variable to compare against")]
		public DebugVariable Variable; //Field offset: 0x0
		[Tooltip("Comparer operator to use")]
		public DebugComparer Comparer; //Field offset: 0x4
		[Tooltip("Value to compare against the chosen variable")]
		public float Value; //Field offset: 0x8

	}

	internal class DebugPacket
	{
		[Tooltip("If false, it won't be checked")]
		public bool Active; //Field offset: 0x10
		[Tooltip("Optional Id. It's used to get or remove DebugPackets in runtime")]
		public int Id; //Field offset: 0x14
		[Tooltip("If true, once the actions are executed, this DebugPacket will delete itself")]
		public bool ExecuteOnce; //Field offset: 0x18
		[Tooltip("Time to wait before checking if conditions are met (use this to avoid low fps drops triggering the conditions when loading the game)")]
		public float InitSleepTime; //Field offset: 0x1C
		[Tooltip("Time to wait before checking if conditions are met again (once they have already been met and if ExecuteOnce is false)")]
		public float ExecuteSleepTime; //Field offset: 0x20
		public ConditionEvaluation ConditionEvaluation; //Field offset: 0x24
		[Tooltip("List of conditions that will be checked each frame")]
		public List<DebugCondition> DebugConditions; //Field offset: 0x28
		public MessageType MessageType; //Field offset: 0x30
		[Multiline]
		public string Message; //Field offset: 0x38
		public bool TakeScreenshot; //Field offset: 0x40
		public string ScreenshotFileName; //Field offset: 0x48
		[Tooltip("If true, it pauses the editor")]
		public bool DebugBreak; //Field offset: 0x50
		public UnityEvent UnityEvents; //Field offset: 0x58
		public List<Action> Callbacks; //Field offset: 0x60
		private bool canBeChecked; //Field offset: 0x68
		private bool executed; //Field offset: 0x69
		private float timePassed; //Field offset: 0x6C

		public bool Check
		{
			 get { } //Length: 5
		}

		public DebugPacket() { }

		public void Executed() { }

		public bool get_Check() { }

		public void Update() { }

	}

	internal enum DebugVariable : int
	{
		Fps = 0,
		Fps_Min = 1,
		Fps_Max = 2,
		Fps_Avg = 3,
		Ram_Allocated = 4,
		Ram_Reserved = 5,
		Ram_Mono = 6,
		Audio_DB = 7,
	}

	internal enum MessageType : int
	{
		Log = 0,
		Warning = 1,
		Error = 2,
	}

	[SerializeField]
	private List<DebugPacket> m_debugPackets; //Field offset: 0x20
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x28
	private G_RamMonitor m_ramMonitor; //Field offset: 0x30
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x38

	protected GraphyDebugger() { }

	public void AddCallbackToAllDebugPacketWithId(Action callback, int id) { }

	public void AddCallbackToFirstDebugPacketWithId(Action callback, int id) { }

	public void AddNewDebugPacket(DebugPacket newDebugPacket) { }

	public void AddNewDebugPacket(int newId, DebugCondition newDebugCondition, MessageType newMessageType, string newMessage, bool newDebugBreak, Action newCallback) { }

	public void AddNewDebugPacket(int newId, List<DebugCondition> newDebugConditions, MessageType newMessageType, string newMessage, bool newDebugBreak, Action newCallback) { }

	public void AddNewDebugPacket(int newId, DebugCondition newDebugCondition, MessageType newMessageType, string newMessage, bool newDebugBreak, List<Action> newCallbacks) { }

	public void AddNewDebugPacket(int newId, List<DebugCondition> newDebugConditions, MessageType newMessageType, string newMessage, bool newDebugBreak, List<Action> newCallbacks) { }

	private void CheckDebugPackets() { }

	private bool CheckIfConditionIsMet(DebugCondition debugCondition) { }

	private void ExecuteOperationsInDebugPacket(DebugPacket debugPacket) { }

	public List<DebugPacket> GetAllDebugPacketsWithId(int packetId) { }

	public DebugPacket GetFirstDebugPacketWithId(int packetId) { }

	private float GetRequestedValueFromDebugVariable(DebugVariable debugVariable) { }

	public void RemoveAllDebugPacketsWithId(int packetId) { }

	public void RemoveFirstDebugPacketWithId(int packetId) { }

	private void Start() { }

	private void Update() { }

}

