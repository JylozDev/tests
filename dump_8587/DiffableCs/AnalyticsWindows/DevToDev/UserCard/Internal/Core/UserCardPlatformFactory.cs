namespace DevToDev.UserCard.Internal.Core;

internal class UserCardPlatformFactory
{

	public UserCardPlatformFactory() { }

	private static IPlatformUserCard CreateAndroidUserCard() { }

	private static IPlatformUserCard CreateIOSUserCard() { }

	private static IPlatformUserCard CreateOSXUserCard() { }

	public static IPlatformUserCard CreateUserCard() { }

	private static IPlatformUserCard CreateWebGLUserCard() { }

	private static IPlatformUserCard CreateWindowsUserCard() { }

	private static IPlatformUserCard CreateWSAUserCard() { }

}

