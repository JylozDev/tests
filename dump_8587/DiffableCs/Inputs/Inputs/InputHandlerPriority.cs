namespace Inputs;

public enum InputHandlerPriority : int
{
	Common = 0,
	OverCommon = 1,
	Dialog = 10,
	ModalDialog = 11,
	Popup = 20,
	Chat = 30,
	AlertPopup = 40,
	ReconnectDialog = 2147483646,
	LoadingScreen = 2147483647,
}

