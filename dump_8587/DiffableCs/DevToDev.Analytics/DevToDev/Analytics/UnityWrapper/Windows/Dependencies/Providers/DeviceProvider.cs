namespace DevToDev.Analytics.UnityWrapper.Windows.Dependencies.Providers;

internal class DeviceProvider : IDeviceProvider
{
	public struct OSVERSIONINFOEX
	{
		internal int OSVersionInfoSize; //Field offset: 0x0
		internal int MajorVersion; //Field offset: 0x4
		internal int MinorVersion; //Field offset: 0x8
		internal int BuildNumber; //Field offset: 0xC
		internal int PlatformId; //Field offset: 0x10
		internal string CSDVersion; //Field offset: 0x18
		internal ushort ServicePackMajor; //Field offset: 0x20
		internal ushort ServicePackMinor; //Field offset: 0x22
		internal short SuiteMask; //Field offset: 0x24
		internal byte ProductType; //Field offset: 0x26
		internal byte Reserved; //Field offset: 0x27

	}

	private readonly ICoppaManager coppaManager; //Field offset: 0x10

	public DeviceProvider(ICoppaManager coppaManager) { }

	public override void CoppaControlEnable() { }

	public override string GetAdvertisingId() { }

	public override DeviceType GetDeviceType() { }

	public override string GetEasClientDeviceInformationId() { }

	public override string GetEngine() { }

	public override Nullable<Boolean> GetIsLimitAdTrackingEnabledState() { }

	public override string GetManufacturer() { }

	public override string GetModel() { }

	public override string GetOs() { }

	public override string GetOsVersion() { }

	public override string GetSerialId() { }

	public override string GetSystemLanguage() { }

	public override int GetTimeZoneOffset() { }

	public override string GetUserAgent() { }

	internal static ushort GetUserDefaultUILanguage() { }

	internal static int RtlGetVersion(ref OSVERSIONINFOEX versionInfo) { }

}

