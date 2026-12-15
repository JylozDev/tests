namespace Models.Models.ShopPacks;

public class ShopPackOwnershipModel
{
	private readonly IOwnedItemsModel<CharacterBodyDescription> _bodySkins; //Field offset: 0x10
	private readonly IOwnedItemsModel<CharacterFBodyDescription> _fBodySkins; //Field offset: 0x18
	private readonly IOwnedItemsModel<CharacterBagDescription> _bagSkins; //Field offset: 0x20
	private readonly IOwnedItemsModel<CharacterMaskDescription> _maskSkins; //Field offset: 0x28
	private readonly IOwnedItemsModel<CharacterKeychainDescription> _keychainSkins; //Field offset: 0x30
	private readonly IOwnedItemsModel<WeaponSkinDescription> _weaponSkins; //Field offset: 0x38
	private readonly IOwnedItemsModel<EmotionDescription> _emotions; //Field offset: 0x40
	private readonly IOwnedItemsModel<CarDescription> _cars; //Field offset: 0x48
	private readonly IOwnedItemsModel<HelicopterDescription> _helicopters; //Field offset: 0x50
	[CompilerGenerated]
	private readonly CoinsModel <CryptoCoins>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IOwnedItemsModel<ShopPackDescription> <PurchasedPacks>k__BackingField; //Field offset: 0x60

	public CoinsModel CryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IOwnedItemsModel<ShopPackDescription> PurchasedPacks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShopPackOwnershipModel(IOwnedItemsModel<CharacterBodyDescription> bodySkins, IOwnedItemsModel<CharacterFBodyDescription> fBodySkins, IOwnedItemsModel<CharacterBagDescription> bagSkins, IOwnedItemsModel<CharacterMaskDescription> maskSkins, IOwnedItemsModel<CharacterKeychainDescription> keychainSkins, IOwnedItemsModel<WeaponSkinDescription> weaponSkins, IOwnedItemsModel<EmotionDescription> emotions, IOwnedItemsModel<CarDescription> cars, IOwnedItemsModel<HelicopterDescription> helicopters, CoinsModel cryptoCoins, IOwnedItemsModel<ShopPackDescription> purchasedPacks) { }

	public void Add(ShopPackItemDescription item) { }

	public bool Contains(ShopPackItemDescription item) { }

	[CompilerGenerated]
	public CoinsModel get_CryptoCoins() { }

	[CompilerGenerated]
	public IOwnedItemsModel<ShopPackDescription> get_PurchasedPacks() { }

}

