namespace Game.Global.Sounds;

public static class SoundDevicesRules
{
	public const int MaxDevicesCount = 32; //Field offset: 0x0

	public static bool TryGetEosDeviceId(RTCAudioInterface audioInterface, string deviceName, out Utf8String deviceId) { }

	public static bool TryGetWwiseDeviceId(string deviceName, out uint deviceId) { }

}

