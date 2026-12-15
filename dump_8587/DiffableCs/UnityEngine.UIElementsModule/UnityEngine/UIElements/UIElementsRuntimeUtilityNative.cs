namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/UIElementsRuntimeUtilityNative.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"Unity.UIElements"})]
internal static class UIElementsRuntimeUtilityNative
{
	private static Action UpdatePanelsCallback; //Field offset: 0x0
	private static Action<Boolean> RepaintPanelsCallback; //Field offset: 0x8
	private static Action RenderOffscreenPanelsCallback; //Field offset: 0x10

	private static void RegisterRenderingCallbacks() { }

	[RequiredByNativeCode]
	public static void RenderOffscreenPanels() { }

	[RequiredByNativeCode]
	public static void RepaintPanels(bool onlyOffscreen) { }

	public static void SetRenderingCallbacks(Action<Boolean> repaintPanels, Action renderOffscreenPanels) { }

	public static void SetUpdateCallback(Action callback) { }

	private static void UnregisterRenderingCallbacks() { }

	public static void UnsetRenderingCallbacks() { }

	[RequiredByNativeCode]
	public static void UpdatePanels() { }

	public static void VisualElementCreation() { }

}

