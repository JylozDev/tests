namespace UnityEngine.Accessibility;

public static class AssistiveSupport
{
	public class NotificationDispatcher : IAccessibilityNotificationDispatcher
	{

		public NotificationDispatcher() { }

		public override void SendLayoutChanged(AccessibilityNode nodeToFocus = null) { }

		public override void SendScreenChanged(AccessibilityNode nodeToFocus = null) { }

	}

	internal enum ScreenReaderStatusOverride : byte
	{
		OSDriven = 0,
		ForceEnabled = 1,
		ForceDisabled = 2,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static readonly IAccessibilityNotificationDispatcher <notificationDispatcher>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<Boolean> screenReaderStatusChanged; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<AccessibilityNode> nodeFocusChanged; //Field offset: 0x10
	private static ScreenReaderStatusOverride s_ScreenReaderStatusOverride; //Field offset: 0x18

	public static AccessibilityHierarchy activeHierarchy
	{
		 get { } //Length: 54
	}

	public static bool isScreenReaderEnabled
	{
		 get { } //Length: 211
	}

	public static IAccessibilityNotificationDispatcher notificationDispatcher
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public static ScreenReaderStatusOverride screenReaderStatusOverride
	{
		 get { } //Length: 79
	}

	private static AssistiveSupport() { }

	public static AccessibilityHierarchy get_activeHierarchy() { }

	public static bool get_isScreenReaderEnabled() { }

	[CompilerGenerated]
	public static IAccessibilityNotificationDispatcher get_notificationDispatcher() { }

	public static ScreenReaderStatusOverride get_screenReaderStatusOverride() { }

	[ExcludeFromCodeCoverage]
	internal static void Initialize() { }

	private static void NodeFocusChanged(AccessibilityNode currentNode) { }

	internal static void ScreenReaderStatusChanged(bool enabled) { }

}

