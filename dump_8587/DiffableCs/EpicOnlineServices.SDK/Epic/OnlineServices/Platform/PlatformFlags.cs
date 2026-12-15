namespace Epic.OnlineServices.Platform;

[Flags]
public enum PlatformFlags : ulong
{
	None = 0,
	LoadingInEditor = 1,
	DisableOverlay = 2,
	DisableSocialOverlay = 4,
	Reserved1 = 8,
	WindowsEnableOverlayD3D9 = 16,
	WindowsEnableOverlayD3D10 = 32,
	WindowsEnableOverlayOpengl = 64,
	ConsoleEnableOverlayAutomaticUnloading = 128,
	EnableOverlayDebugLogging = 256,
}

