namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class AsymmetricKeyExchangeFormatter
{

	protected AsymmetricKeyExchangeFormatter() { }

	public abstract Byte[] CreateKeyExchange(Byte[] data) { }

}

