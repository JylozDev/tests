namespace DevToDev.Core.External.Dependencies.Providers;

internal interface IDeviceProvider
{

	public void CoppaControlEnable() { }

	public string GetAdvertisingId() { }

	public DeviceType GetDeviceType() { }

	public string GetEasClientDeviceInformationId() { }

	public string GetEngine() { }

	public Nullable<Boolean> GetIsLimitAdTrackingEnabledState() { }

	public string GetManufacturer() { }

	public string GetModel() { }

	public string GetOs() { }

	public string GetOsVersion() { }

	public string GetSerialId() { }

	public string GetSystemLanguage() { }

	public int GetTimeZoneOffset() { }

	public string GetUserAgent() { }

}

