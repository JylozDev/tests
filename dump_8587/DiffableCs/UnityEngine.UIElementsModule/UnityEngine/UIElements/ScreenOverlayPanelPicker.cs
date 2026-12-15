namespace UnityEngine.UIElements;

internal class ScreenOverlayPanelPicker
{

	public ScreenOverlayPanelPicker() { }

	private bool GetCapturingPanel(int pointerId, out BaseVisualElementPanel capturingPanel) { }

	public bool TryPick(BaseRuntimePanel panel, int pointerId, Vector2 screenPosition, Vector2 delta, Nullable<Int32> targetDisplay, out bool captured) { }

}

