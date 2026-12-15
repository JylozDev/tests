namespace Epic.OnlineServices.Utils;

public class WindowsPlatformInterfaceProvider : IEosPlatformInterfaceProvider
{
	private PlatformInterface _platformInterface; //Field offset: 0x10

	public WindowsPlatformInterfaceProvider() { }

	private WindowsOptions CreatePlatformOptions(string productId, string sandboxId, string deploymentId, string clientId, string clientSecret, out IntegratedPlatformOptionsContainer integratedPlatformOptionsContainer) { }

	public override bool Provide(string productId, string sandboxId, string deploymentId, string clientId, string clientSecret, out PlatformInterface platformInterface) { }

	public override void Release() { }

}

