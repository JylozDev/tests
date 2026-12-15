namespace UnityEngine.Accessibility;

[NativeHeader("Modules/Accessibility/Native/AccessibilityManager.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.AccessibilityModule"})]
internal class AccessibilityManager
{
	private sealed class ExclusiveLock : IDisposable
	{
		private bool m_Disposed; //Field offset: 0x10

		public ExclusiveLock() { }

		public override void Dispose() { }

		protected virtual void Finalize() { }

		private void InternalDispose() { }

	}

	private class Nested
	{
		internal static readonly AccessibilityManager s_Instance; //Field offset: 0x0

		private static Nested() { }

	}

	internal enum Notification : byte
	{
		None = 0,
		ScreenReaderStatusChanged = 1,
		ElementFocused = 2,
		ElementUnfocused = 3,
		FontScaleChanged = 4,
		BoldTextStatusChanged = 5,
		ClosedCaptioningStatusChanged = 6,
	}

	internal struct NotificationContext
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private AccessibilityNode <focusedNode>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private float <fontScale>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <isBoldTextEnabled>k__BackingField; //Field offset: 0xC
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <isClosedCaptioningEnabled>k__BackingField; //Field offset: 0xD
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <isScreenReaderEnabled>k__BackingField; //Field offset: 0xE
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private Notification <notification>k__BackingField; //Field offset: 0xF

		public AccessibilityNode focusedNode
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public float fontScale
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 6
			[CompilerGenerated]
			 set { } //Length: 6
		}

		public bool isBoldTextEnabled
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public bool isClosedCaptioningEnabled
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public bool isScreenReaderEnabled
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public Notification notification
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[IsReadOnly]
		public AccessibilityNode get_focusedNode() { }

		[CompilerGenerated]
		[IsReadOnly]
		public float get_fontScale() { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_isBoldTextEnabled() { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_isClosedCaptioningEnabled() { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool get_isScreenReaderEnabled() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Notification get_notification() { }

		[CompilerGenerated]
		public void set_focusedNode(AccessibilityNode value) { }

		[CompilerGenerated]
		public void set_fontScale(float value) { }

		[CompilerGenerated]
		public void set_isBoldTextEnabled(bool value) { }

		[CompilerGenerated]
		public void set_isClosedCaptioningEnabled(bool value) { }

		[CompilerGenerated]
		public void set_isScreenReaderEnabled(bool value) { }

		[CompilerGenerated]
		public void set_notification(Notification value) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Boolean> screenReaderStatusChanged; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<AccessibilityNode> nodeFocusChanged; //Field offset: 0x8
	internal static Queue<NotificationContext> asyncNotificationContexts; //Field offset: 0x10
	private bool m_RefreshNodeFramesRequested; //Field offset: 0x10

	public static event Action<AccessibilityNode> nodeFocusChanged
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	public static event Action<Boolean> screenReaderStatusChanged
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	public static AccessibilityManager instance
	{
		 get { } //Length: 78
	}

	public static bool isSupportedPlatform
	{
		 get { } //Length: 98
	}

	private static AccessibilityManager() { }

	private AccessibilityManager() { }

	[CompilerGenerated]
	internal static int <Internal_GetNextOrPreviousSiblingId>g__IndexOf|30_0(T elementToFind, IReadOnlyList<T> list) { }

	[CompilerGenerated]
	public static void add_nodeFocusChanged(Action<AccessibilityNode> value) { }

	[CompilerGenerated]
	public static void add_screenReaderStatusChanged(Action<Boolean> value) { }

	public static AccessibilityManager get_instance() { }

	public static bool get_isSupportedPlatform() { }

	internal static IDisposable GetExclusiveLock() { }

	[RequiredByNativeCode]
	internal static bool Internal_GetFirstOrLastChildId(int nodeId, bool first, out int childId) { }

	[RequiredByNativeCode]
	internal static bool Internal_GetFirstOrLastRootNodeId(bool first, out int managedRootId) { }

	[RequiredByNativeCode]
	internal static bool Internal_GetNextOrPreviousSiblingId(int nodeId, bool next, out int siblingId) { }

	[RequiredByNativeCode]
	internal static bool Internal_GetNode(int nodeId, ref AccessibilityNodeData nodeData) { }

	[RequiredByNativeCode]
	internal static int Internal_GetNodeIdAt(float x, float y) { }

	[RequiredByNativeCode]
	internal static Int32[] Internal_GetRootNodeIds() { }

	[ExcludeFromCodeCoverage]
	[RequiredByNativeCode]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.AccessibilityModule"})]
	internal static void Internal_Initialize() { }

	[RequiredByNativeCode]
	internal static void Internal_LateUpdate() { }

	[RequiredByNativeCode]
	internal static void Internal_OnScreenReaderStatusChanged(bool enabled) { }

	[RequiredByNativeCode]
	internal static void Internal_OnWindowGeometryChanged() { }

	[RequiredByNativeCode]
	internal static void Internal_Update() { }

	private void Internal_Update_Impl() { }

	internal static bool IsScreenReaderEnabled() { }

	[ThreadSafe]
	private static void Lock() { }

	internal static void QueueNotification(NotificationContext notification) { }

	internal void QueueNotification_Impl(NotificationContext notification) { }

	[CompilerGenerated]
	public static void remove_nodeFocusChanged(Action<AccessibilityNode> value) { }

	[CompilerGenerated]
	public static void remove_screenReaderStatusChanged(Action<Boolean> value) { }

	internal static void SendLayoutChangedNotification(int nodeId = -1) { }

	internal static void SendScreenChangedNotification(int nodeId = -1) { }

	[ThreadSafe]
	private static void Unlock() { }

}

