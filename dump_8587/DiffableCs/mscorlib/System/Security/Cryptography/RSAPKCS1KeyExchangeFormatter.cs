namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAPKCS1KeyExchangeFormatter : AsymmetricKeyExchangeFormatter
{
	private RandomNumberGenerator RngValue; //Field offset: 0x10
	private RSA _rsaKey; //Field offset: 0x18
	private Nullable<Boolean> _rsaOverridesEncrypt; //Field offset: 0x20

	private bool OverridesEncrypt
	{
		private get { } //Length: 471
	}

	public RandomNumberGenerator Rng
	{
		 get { } //Length: 5
	}

	public RSAPKCS1KeyExchangeFormatter(AsymmetricAlgorithm key) { }

	public virtual Byte[] CreateKeyExchange(Byte[] rgbData) { }

	private bool get_OverridesEncrypt() { }

	public RandomNumberGenerator get_Rng() { }

}

