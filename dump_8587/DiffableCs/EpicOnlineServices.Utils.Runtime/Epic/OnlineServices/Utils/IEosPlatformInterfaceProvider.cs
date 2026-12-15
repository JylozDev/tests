namespace Epic.OnlineServices.Utils;

public interface IEosPlatformInterfaceProvider
{

	public bool Provide(string productId, string sandboxId, string deploymentId, string clientId, string clientSecret, out PlatformInterface platformInterface) { }

	public void Release() { }

}

