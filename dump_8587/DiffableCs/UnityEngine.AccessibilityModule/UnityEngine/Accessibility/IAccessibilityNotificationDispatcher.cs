namespace UnityEngine.Accessibility;

public interface IAccessibilityNotificationDispatcher
{

	public void SendLayoutChanged(AccessibilityNode nodeToFocus = null) { }

	public void SendScreenChanged(AccessibilityNode nodeToFocus = null) { }

}

