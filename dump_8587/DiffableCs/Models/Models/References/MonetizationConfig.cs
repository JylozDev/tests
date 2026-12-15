namespace Models.References;

[BinarySerializable]
public class MonetizationConfig
{
	[CompilerGenerated]
	private readonly bool <IsCryptoCoinsPackEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsShopPackEnabled>k__BackingField; //Field offset: 0x11

	public bool IsCryptoCoinsPackEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsShopPackEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MonetizationConfig(bool isCryptoCoinsPackEnabled, bool isShopPackEnabled) { }

	[CompilerGenerated]
	public bool get_IsCryptoCoinsPackEnabled() { }

	[CompilerGenerated]
	public bool get_IsShopPackEnabled() { }

}

