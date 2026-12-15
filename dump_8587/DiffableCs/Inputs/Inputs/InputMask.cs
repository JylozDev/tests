namespace Inputs;

[Flags]
public enum InputMask : int
{
	MainAction = 1,
	MainLook = 2,
	Main = 3,
	Movement = 4,
	Back = 8,
	Interact = 16,
	Notification = 32,
	VoiceChat = 64,
	ModalScreen = 31,
	FullScreen = 95,
	All = -1,
}

