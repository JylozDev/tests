namespace Models.Models.BattlePass;

public class BattlePassAwardsModel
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
	private readonly CoinsModel _cryptoCoins; //Field offset: 0x58

	public BattlePassAwardsModel(IOwnedItemsModel<CharacterBodyDescription> bodySkins, IOwnedItemsModel<CharacterFBodyDescription> fBodySkins, IOwnedItemsModel<CharacterBagDescription> bagSkins, IOwnedItemsModel<CharacterMaskDescription> maskSkins, IOwnedItemsModel<CharacterKeychainDescription> keychainSkins, IOwnedItemsModel<WeaponSkinDescription> weaponSkins, IOwnedItemsModel<EmotionDescription> emotions, IOwnedItemsModel<CarDescription> cars, IOwnedItemsModel<HelicopterDescription> helicopters, CoinsModel cryptoCoins) { }

	public void Award(BattlePassPremiumRewardDescription reward) { }

	private void AwardBodySkins(BattlePassPremiumRewardDescription reward) { }

	private bool IsBodySkinsOwned(BattlePassPremiumRewardDescription reward) { }

	public bool IsRewardSkinsOwned(BattlePassPremiumRewardDescription reward) { }

}

