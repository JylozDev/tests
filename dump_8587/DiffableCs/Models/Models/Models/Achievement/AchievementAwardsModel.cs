namespace Models.Models.Achievement;

public class AchievementAwardsModel
{
	private readonly IOwnedItemsModel<CarDescription> _cars; //Field offset: 0x10
	private readonly IOwnedItemsModel<HelicopterDescription> _helicopters; //Field offset: 0x18
	private readonly IOwnedItemsModel<WeaponSkinDescription> _weaponSkins; //Field offset: 0x20
	private readonly IOwnedItemsModel<EmotionDescription> _emotions; //Field offset: 0x28
	private readonly IOwnedItemsModel<CharacterBodyDescription> _bodySkins; //Field offset: 0x30
	private readonly IOwnedItemsModel<CharacterFBodyDescription> _fBodySkins; //Field offset: 0x38
	private readonly IOwnedItemsModel<CharacterBagDescription> _bagSkins; //Field offset: 0x40
	private readonly IOwnedItemsModel<CharacterMaskDescription> _maskSkins; //Field offset: 0x48
	private readonly IOwnedItemsModel<CharacterKeychainDescription> _keychains; //Field offset: 0x50

	public AchievementAwardsModel(IOwnedItemsModel<CarDescription> cars, IOwnedItemsModel<HelicopterDescription> helicopters, IOwnedItemsModel<WeaponSkinDescription> weaponSkins, IOwnedItemsModel<EmotionDescription> emotions, IOwnedItemsModel<CharacterBodyDescription> bodySkins, IOwnedItemsModel<CharacterFBodyDescription> fBodySkins, IOwnedItemsModel<CharacterBagDescription> bagSkins, IOwnedItemsModel<CharacterMaskDescription> maskSkins, IOwnedItemsModel<CharacterKeychainDescription> keychains) { }

	public List<IEnumItem> Award(AchievementDescription achievement) { }

	private void AwardCollection(IReadOnlyList<T> items, IOwnedItemsModel<T> ownedItemsModel, List<IEnumItem> grantedSkins) { }

}

