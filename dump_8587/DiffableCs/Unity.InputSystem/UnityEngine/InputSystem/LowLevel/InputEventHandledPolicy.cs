namespace UnityEngine.InputSystem.LowLevel;

internal enum InputEventHandledPolicy : int
{
	SuppressStateUpdates = 0,
	SuppressActionEventNotifications = 1,
	Default = 1,
}

