namespace Models.References.ShopPack;

[Extension]
public static class ShopPackItemDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadShopPackItemDescription(IBinaryReadStream stream0, ReadOnlyEnum<CarDescription> CarDescriptionEnum, ReadOnlyEnum<CharacterBagDescription> CharacterBagDescriptionEnum, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<CharacterKeychainDescription> CharacterKeychainDescriptionEnum, ReadOnlyEnum<CharacterMaskDescription> CharacterMaskDescriptionEnum, ReadOnlyEnum<EmotionDescription> EmotionDescriptionEnum, ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionEnum, ReadOnlyEnum<WeaponSkinDescription> WeaponSkinDescriptionEnum, out ShopPackItemDescription value0) { }

	[Extension]
	public static void WriteShopPackItemDescription(IBinaryWriteStream stream0, ShopPackItemDescription value) { }

}

