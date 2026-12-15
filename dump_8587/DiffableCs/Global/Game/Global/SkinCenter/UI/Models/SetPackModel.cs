namespace Game.Global.SkinCenter.UI.Models;

[IsReadOnly]
public struct SetPackModel
{
	public readonly long EndTs; //Field offset: 0x0
	public readonly List<ShopPackDescription> Packs; //Field offset: 0x8

	public SetPackModel(long endTs, List<ShopPackDescription> packs) { }

}

