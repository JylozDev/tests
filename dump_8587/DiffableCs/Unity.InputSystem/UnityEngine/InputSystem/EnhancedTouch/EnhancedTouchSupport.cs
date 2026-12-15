namespace UnityEngine.InputSystem.EnhancedTouch;

public static class EnhancedTouchSupport
{

	public static bool enabled
	{
		 get { } //Length: 85
	}

	[Conditional("DEBUG")]
	[Conditional("UNITY_EDITOR")]
	internal static void CheckEnabled() { }

	public static void Disable() { }

	public static void Enable() { }

	public static bool get_enabled() { }

	private static void OnDeviceChange(InputDevice device, InputDeviceChange change) { }

	private static void OnSettingsChange() { }

	internal static void Reset() { }

	private static void SetUpState() { }

	internal static void TearDownState() { }

}

