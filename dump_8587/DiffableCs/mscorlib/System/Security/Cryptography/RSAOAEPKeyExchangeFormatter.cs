namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter
{
	private RSA _rsaKey; //Field offset: 0x10
	private Nullable<Boolean> _rsaOverridesEncrypt; //Field offset: 0x18

	private bool OverridesEncrypt
	{
		private get { } //Length: 471
	}

	public RSAOAEPKeyExchangeFormatter(AsymmetricAlgorithm key) { }

	public virtual Byte[] CreateKeyExchange(Byte[] rgbData) { }

	private bool get_OverridesEncrypt() { }

}

