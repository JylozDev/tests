namespace Game.Global.SkinCenter.ViewDescriptions;

public class SkinCenterLocalization : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Emotions>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Cars>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Helicopters>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Tabs")]
	[SerializeField]
	private LocalizedString <CharactersTab>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <VehiclesTab>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <WeaponsTab>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <PacksTab>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <BattlePassTab>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[Header("Requirements")]
	[SerializeField]
	private LocalizedString <CustomizationIsUnavailable>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[Header("Back hint")]
	[SerializeField]
	private LocalizedString <BackHintText>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <CloseHintText>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[Header("Modal Vehicle Respawn Attention")]
	[SerializeField]
	private LocalizedString <ModalVehicleRespawnTitle>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Text <ModalVehicleRespawnDescriptionText>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Header("Modal Confirm Buy Pack")]
	[SerializeField]
	private LocalizedString <NotEnoughCoins>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Text <ShopLockedNotification>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Header("Modal Confirm Buy Shop Pack")]
	[SerializeField]
	private LocalizedString <ModalBuyShopPackTitle>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<String> <ModalBuyShopPackDescription>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<String, Money> <ModalBuyShopPackPartsDescription>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[Header("Modal Shop Pack Purchased")]
	[SerializeField]
	private ReadOnly<String> <ShopPackPurchasedDescription>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ShopPackPurchasedGoToRewards>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Money> <BuyText>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[Header("Cosmetic plate")]
	[SerializeField]
	private Text <CosmeticTooltipTitle>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private Text <CosmeticTooltipDescription>k__BackingField; //Field offset: 0xC8
	[SerializeField]
	private WeaponTypeTitles[] _weaponTypes; //Field offset: 0xD0
	[SerializeField]
	private CharacterGroupTitles[] _characterTypes; //Field offset: 0xD8
	private readonly Dictionary<SkinCenterWeaponType, LocalizedString> _weaponDict; //Field offset: 0xE0
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, LocalizedString> <WeaponTypes>k__BackingField; //Field offset: 0xE8
	private readonly Dictionary<SkinCenterCharacterType, LocalizedString> _characterDict; //Field offset: 0xF0
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<SkinCenterCharacterType, LocalizedString> <CharacterTypes>k__BackingField; //Field offset: 0xF8

	public private LocalizedString BackHintText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString BattlePassTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnly<Money> BuyText
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 21
	}

	public private LocalizedString Cars
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString CharactersTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<SkinCenterCharacterType, LocalizedString> CharacterTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString CloseHintText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text CosmeticTooltipDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text CosmeticTooltipTitle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString CustomizationIsUnavailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Emotions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Helicopters
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnly<String> ModalBuyShopPackDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 21
	}

	public private ReadOnly<String, Money> ModalBuyShopPackPartsDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 21
	}

	public private LocalizedString ModalBuyShopPackTitle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Text ModalVehicleRespawnDescriptionText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString ModalVehicleRespawnTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString NotEnoughCoins
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private LocalizedString PacksTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text ShopLockedNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ReadOnly<String> ShopPackPurchasedDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 21
	}

	public private LocalizedString ShopPackPurchasedGoToRewards
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString VehiclesTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString WeaponsTab
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, LocalizedString> WeaponTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public SkinCenterLocalization() { }

	[CompilerGenerated]
	public LocalizedString get_BackHintText() { }

	[CompilerGenerated]
	public LocalizedString get_BattlePassTab() { }

	[CompilerGenerated]
	public ReadOnly<Money> get_BuyText() { }

	[CompilerGenerated]
	public LocalizedString get_Cars() { }

	[CompilerGenerated]
	public LocalizedString get_CharactersTab() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<SkinCenterCharacterType, LocalizedString> get_CharacterTypes() { }

	[CompilerGenerated]
	public LocalizedString get_CloseHintText() { }

	[CompilerGenerated]
	public Text get_CosmeticTooltipDescription() { }

	[CompilerGenerated]
	public Text get_CosmeticTooltipTitle() { }

	[CompilerGenerated]
	public LocalizedString get_CustomizationIsUnavailable() { }

	[CompilerGenerated]
	public LocalizedString get_Emotions() { }

	[CompilerGenerated]
	public LocalizedString get_Helicopters() { }

	[CompilerGenerated]
	public ReadOnly<String> get_ModalBuyShopPackDescription() { }

	[CompilerGenerated]
	public ReadOnly<String, Money> get_ModalBuyShopPackPartsDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ModalBuyShopPackTitle() { }

	[CompilerGenerated]
	public Text get_ModalVehicleRespawnDescriptionText() { }

	[CompilerGenerated]
	public LocalizedString get_ModalVehicleRespawnTitle() { }

	[CompilerGenerated]
	public LocalizedString get_NotEnoughCoins() { }

	[CompilerGenerated]
	public LocalizedString get_PacksTab() { }

	[CompilerGenerated]
	public Text get_ShopLockedNotification() { }

	[CompilerGenerated]
	public ReadOnly<String> get_ShopPackPurchasedDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ShopPackPurchasedGoToRewards() { }

	[CompilerGenerated]
	public LocalizedString get_VehiclesTab() { }

	[CompilerGenerated]
	public LocalizedString get_WeaponsTab() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, LocalizedString> get_WeaponTypes() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BackHintText(LocalizedString value) { }

	[CompilerGenerated]
	private void set_BattlePassTab(LocalizedString value) { }

	[CompilerGenerated]
	private void set_BuyText(ReadOnly<Money> value) { }

	[CompilerGenerated]
	private void set_Cars(LocalizedString value) { }

	[CompilerGenerated]
	private void set_CharactersTab(LocalizedString value) { }

	[CompilerGenerated]
	private void set_CharacterTypes(ReadOnlyDictionaryNonAlloc<SkinCenterCharacterType, LocalizedString> value) { }

	[CompilerGenerated]
	private void set_CloseHintText(LocalizedString value) { }

	[CompilerGenerated]
	private void set_CosmeticTooltipDescription(Text value) { }

	[CompilerGenerated]
	private void set_CosmeticTooltipTitle(Text value) { }

	[CompilerGenerated]
	private void set_CustomizationIsUnavailable(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Emotions(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Helicopters(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalBuyShopPackDescription(ReadOnly<String> value) { }

	[CompilerGenerated]
	private void set_ModalBuyShopPackPartsDescription(ReadOnly<String, Money> value) { }

	[CompilerGenerated]
	private void set_ModalBuyShopPackTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ModalVehicleRespawnDescriptionText(Text value) { }

	[CompilerGenerated]
	private void set_ModalVehicleRespawnTitle(LocalizedString value) { }

	[CompilerGenerated]
	private void set_NotEnoughCoins(LocalizedString value) { }

	[CompilerGenerated]
	private void set_PacksTab(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ShopLockedNotification(Text value) { }

	[CompilerGenerated]
	private void set_ShopPackPurchasedDescription(ReadOnly<String> value) { }

	[CompilerGenerated]
	private void set_ShopPackPurchasedGoToRewards(LocalizedString value) { }

	[CompilerGenerated]
	private void set_VehiclesTab(LocalizedString value) { }

	[CompilerGenerated]
	private void set_WeaponsTab(LocalizedString value) { }

	[CompilerGenerated]
	private void set_WeaponTypes(ReadOnlyDictionaryNonAlloc<SkinCenterWeaponType, LocalizedString> value) { }

}

