namespace Game.Global.SkinCenter.UI.Models;

public class FeaturedPackModel
{
	public readonly ShopPackDescription Pack; //Field offset: 0x10
	public readonly long EndTs; //Field offset: 0x18
	public readonly int CryptoCoinsPrice; //Field offset: 0x20

	public FeaturedPackModel(ShopPackDescription pack, long endTs, int cryptoCoinsPrice) { }

}

