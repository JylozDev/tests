namespace Game.Global;

public static class PublicIdEncryptor
{
	private const long _selfEncryptionKey = 3735928559; //Field offset: 0x0
	private const long _otherEncryptionKey = 4276869869; //Field offset: 0x0

	public static string EncryptOther(long publicId) { }

	public static string EncryptSelf(long publicId) { }

}

