namespace UnityEngine.UIElements;

internal static class PointerDeviceState
{
	[Flags]
	public enum LocationFlag : int
	{
		None = 0,
		OutsidePanel = 1,
	}

	private struct PointerLocation
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private Vector3 <Position>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private IPanel <Panel>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private LocationFlag <Flags>k__BackingField; //Field offset: 0x18

		internal LocationFlag Flags
		{
			[CompilerGenerated]
			[IsReadOnly]
			internal get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		internal IPanel Panel
		{
			[CompilerGenerated]
			[IsReadOnly]
			internal get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		internal Vector3 Position
		{
			[CompilerGenerated]
			[IsReadOnly]
			internal get { } //Length: 18
			[CompilerGenerated]
			private set { } //Length: 9314
		}

		[CompilerGenerated]
		[IsReadOnly]
		internal LocationFlag get_Flags() { }

		[CompilerGenerated]
		[IsReadOnly]
		internal IPanel get_Panel() { }

		[CompilerGenerated]
		[IsReadOnly]
		internal Vector3 get_Position() { }

		[CompilerGenerated]
		private void set_Flags(LocationFlag value) { }

		[CompilerGenerated]
		private void set_Panel(IPanel value) { }

		[CompilerGenerated]
		private void set_Position(Vector3 value) { }

		internal void SetLocation(Vector3 position, IPanel panel) { }

	}

	internal class RuntimePointerState
	{
		internal struct RaycastHit
		{
			public float distance; //Field offset: 0x0
			public Collider collider; //Field offset: 0x8
			public UIDocument document; //Field offset: 0x10
			public VisualElement element; //Field offset: 0x18

		}

		public RaycastHit hit; //Field offset: 0x10
		public int updateFrameCount; //Field offset: 0x30

		public RuntimePointerState() { }

		public override void Reset() { }

	}

	internal class ScreenPointerState : RuntimePointerState
	{
		public Vector2 mousePosition; //Field offset: 0x38
		public Nullable<Int32> targetDisplay; //Field offset: 0x40

		public ScreenPointerState() { }

		public virtual void Reset() { }

	}

	internal class TrackedPointerState : RuntimePointerState
	{
		public Vector3 worldPosition; //Field offset: 0x38
		public Quaternion worldOrientation; //Field offset: 0x44
		public float maxDistance; //Field offset: 0x54

		public Ray worldRay
		{
			 get { } //Length: 417
		}

		public TrackedPointerState() { }

		public Ray get_worldRay() { }

		public virtual void Reset() { }

	}

	private static RuntimePointerState[] s_RuntimePointerStates; //Field offset: 0x0
	private static PointerLocation[] s_PlayerPointerLocations; //Field offset: 0x8
	private static Int32[] s_PressedButtons; //Field offset: 0x10
	private static readonly RuntimePanel[] s_PlayerPanelWithSoftPointerCapture; //Field offset: 0x18
	private static readonly UIDocument[] s_WorldSpaceDocumentWithSoftPointerCapture; //Field offset: 0x20
	private static readonly Camera[] s_CameraWithSoftPointerCapture; //Field offset: 0x28

	private static PointerDeviceState() { }

	internal static Camera GetCameraWithSoftPointerCapture(int pointerId) { }

	public static IPanel GetPanel(int pointerId, ContextType contextType) { }

	internal static RuntimePanel GetPlayerPanelWithSoftPointerCapture(int pointerId) { }

	public static Vector3 GetPointerDeltaPosition(int pointerId, ContextType contextType, Vector3 newPosition) { }

	public static Vector3 GetPointerPosition(int pointerId, ContextType contextType) { }

	public static int GetPressedButtons(int pointerId) { }

	internal static ScreenPointerState GetScreenPointerState(int pointerId, bool createIfNull = false) { }

	internal static TrackedPointerState GetTrackedState(int pointerId, bool createIfNull = false) { }

	internal static UIDocument GetWorldSpaceDocumentWithSoftPointerCapture(int pointerId) { }

	internal static bool HasAdditionalPressedButtons(int pointerId, int exceptButtonId) { }

	private static bool HasFlagFast(LocationFlag flagSet, LocationFlag flag) { }

	public static bool HasLocationFlag(int pointerId, ContextType contextType, LocationFlag flag) { }

	public static void PressButton(int pointerId, int buttonId) { }

	public static void ReleaseAllButtons(int pointerId) { }

	public static void ReleaseButton(int pointerId, int buttonId) { }

	internal static void RemoveDocumentData(UIDocument document) { }

	internal static void RemovePanelData(IPanel panel) { }

	internal static void RemoveTrackedState(int pointerId) { }

	public static void SavePointerPosition(int pointerId, Vector3 position, IPanel panel, ContextType contextType) { }

	internal static void SetElementWithSoftPointerCapture(int pointerId, VisualElement element, Camera camera) { }

}

