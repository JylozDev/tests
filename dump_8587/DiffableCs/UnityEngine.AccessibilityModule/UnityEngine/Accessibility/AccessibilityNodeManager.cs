namespace UnityEngine.Accessibility;

[NativeHeader("Modules/Accessibility/Native/AccessibilityNodeManager.h")]
internal static class AccessibilityNodeManager
{

	internal static bool CreateNativeNodeWithData(AccessibilityNodeData nodeData) { }

	private static bool CreateNativeNodeWithData_Injected(in AccessibilityNodeData nodeData) { }

	internal static void DestroyNativeNode(int nodeId) { }

	[RequiredByNativeCode]
	internal static bool Internal_InvokeDecremented(int nodeId) { }

	[RequiredByNativeCode]
	internal static bool Internal_InvokeDismissed(int nodeId) { }

	[RequiredByNativeCode]
	internal static void Internal_InvokeFocusChanged(int nodeId, bool isNodeFocused) { }

	[RequiredByNativeCode]
	internal static bool Internal_InvokeIncremented(int nodeId) { }

	[RequiredByNativeCode]
	internal static bool Internal_InvokeNodeInvoked(int nodeId) { }

	[RequiredByNativeCode]
	internal static bool Internal_InvokeScrolled(int nodeId, AccessibilityScrollDirection direction) { }

	internal static void SetFrame(int nodeId, Rect frame) { }

	private static void SetFrame_Injected(int nodeId, in Rect frame) { }

}

