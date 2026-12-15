namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IDeviceService : IReleasable
{

	public SdkVersions CheckSdkVersionChanges() { }

	public void CoppaControlEnable() { }

	public string GetDeviceId() { }

	public DeviceInfo GetDeviceInfo() { }

	public Task<DisplayInfo> GetDisplayInfo() { }

	public string GetUuid() { }

	public bool TryUpdateDeviceId() { }

}

