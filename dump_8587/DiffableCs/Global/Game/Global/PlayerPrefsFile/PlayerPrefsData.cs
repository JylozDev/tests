namespace Game.Global.PlayerPrefsFile;

public class PlayerPrefsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, IPrimitiveData`1<String>> <>9__112_0; //Field offset: 0x8
		public static Func<RevealContainerPrefsData> <>9__112_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<String> <.ctor>b__112_0(int _) { }

		internal RevealContainerPrefsData <.ctor>b__112_2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass112_0
	{
		public int sectorSettlementsCount; //Field offset: 0x10

		public <>c__DisplayClass112_0() { }

		internal SetData<Int32> <.ctor>b__1(int _) { }

	}

	private const int _revealedAchievementStickersCapacity = 32; //Field offset: 0x0
	[CompilerGenerated]
	private readonly PlayerPrefsPresentationData <PresentationData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReputationPrefsData <ReputationData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TaxCollectionPrefsData <TaxCollectionPrefsData>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ShowClanBattleEnter>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ClanRequestsLastVisitTs>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <EarlyBuildMenuPopup>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <RefreshCollectionPopup>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <MoveBuilderSlotWithLootWithoutConfirmation>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <BuyCargoFromCargoSellerWithoutConfirmationDialog>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <DropItemAwayFromInventoryWithoutConfirmationDialog>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <SwitchPaidCopPresetWithoutConfirmation>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <FinishCopJobWithoutConfirmation>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <FinishPartyCopJobWithoutConfirmation>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <SkipConfiscationRealmPopup>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastShowConfiscationRealmPopupTs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastShowConfiscationNotificationTs>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ConfiscationLastRealmId>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastRealmResidenceTs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ClanAppointmentsClickTs>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ClanProtectionClickTs>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <WasInParty>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSoloEasyModeSelected>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IntData <RealmId>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly DictionaryData<Int32, IPrimitiveData`1<String>> <ClanRealmSectors>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly DictionaryData<Int32, SetData`1<Int32>> <RealmSettlements>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <LastRealmCameraDistance>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <LastRealmCameraX>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <LastRealmCameraZ>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsObjectivesPanelVisible>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly SetData<String> <VendorNewlyUnlockedItems>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <VendorTreeNotifiedImprisonmentYears>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly SetData<String> <VendorTreeNewNodes>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly SetData<String> <RevealedAchievementStickers>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly ListData<RevealContainerPrefsData> <RevealContainers>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly UnlockedSkinsData <UnlockedSkinsData>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly PrimitiveData<Int64> <CreationTs>k__BackingField; //Field offset: 0x140

	public IPrimitiveData<Boolean> BuyCargoFromCargoSellerWithoutConfirmationDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ClanAppointmentsClickTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ClanProtectionClickTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DictionaryData<Int32, IPrimitiveData`1<String>> ClanRealmSectors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ClanRequestsLastVisitTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> ConfiscationLastRealmId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PrimitiveData<Int64> CreationTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> DropItemAwayFromInventoryWithoutConfirmationDialog
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> EarlyBuildMenuPopup
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> FinishCopJobWithoutConfirmation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> FinishPartyCopJobWithoutConfirmation
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsObjectivesPanelVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsSoloEasyModeSelected
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> LastRealmCameraDistance
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> LastRealmCameraX
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> LastRealmCameraZ
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> LastRealmResidenceTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> LastShowConfiscationNotificationTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> LastShowConfiscationRealmPopupTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> MoveBuilderSlotWithLootWithoutConfirmation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerPrefsPresentationData PresentationData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IntData RealmId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DictionaryData<Int32, SetData`1<Int32>> RealmSettlements
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> RefreshCollectionPopup
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReputationPrefsData ReputationData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ListData<RevealContainerPrefsData> RevealContainers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SetData<String> RevealedAchievementStickers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> ShowClanBattleEnter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> SkipConfiscationRealmPopup
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> SwitchPaidCopPresetWithoutConfirmation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TaxCollectionPrefsData TaxCollectionPrefsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UnlockedSkinsData UnlockedSkinsData
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SetData<String> VendorNewlyUnlockedItems
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SetData<String> VendorTreeNewNodes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> VendorTreeNotifiedImprisonmentYears
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> WasInParty
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerPrefsData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_BuyCargoFromCargoSellerWithoutConfirmationDialog() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ClanAppointmentsClickTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ClanProtectionClickTs() { }

	[CompilerGenerated]
	public DictionaryData<Int32, IPrimitiveData`1<String>> get_ClanRealmSectors() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ClanRequestsLastVisitTs() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ConfiscationLastRealmId() { }

	[CompilerGenerated]
	public PrimitiveData<Int64> get_CreationTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_DropItemAwayFromInventoryWithoutConfirmationDialog() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_EarlyBuildMenuPopup() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_FinishCopJobWithoutConfirmation() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_FinishPartyCopJobWithoutConfirmation() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsObjectivesPanelVisible() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSoloEasyModeSelected() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_LastRealmCameraDistance() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_LastRealmCameraX() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_LastRealmCameraZ() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastRealmResidenceTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastShowConfiscationNotificationTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastShowConfiscationRealmPopupTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_MoveBuilderSlotWithLootWithoutConfirmation() { }

	[CompilerGenerated]
	public PlayerPrefsPresentationData get_PresentationData() { }

	[CompilerGenerated]
	public IntData get_RealmId() { }

	[CompilerGenerated]
	public DictionaryData<Int32, SetData`1<Int32>> get_RealmSettlements() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_RefreshCollectionPopup() { }

	[CompilerGenerated]
	public ReputationPrefsData get_ReputationData() { }

	[CompilerGenerated]
	public ListData<RevealContainerPrefsData> get_RevealContainers() { }

	[CompilerGenerated]
	public SetData<String> get_RevealedAchievementStickers() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ShowClanBattleEnter() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_SkipConfiscationRealmPopup() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_SwitchPaidCopPresetWithoutConfirmation() { }

	[CompilerGenerated]
	public TaxCollectionPrefsData get_TaxCollectionPrefsData() { }

	[CompilerGenerated]
	public UnlockedSkinsData get_UnlockedSkinsData() { }

	[CompilerGenerated]
	public SetData<String> get_VendorNewlyUnlockedItems() { }

	[CompilerGenerated]
	public SetData<String> get_VendorTreeNewNodes() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_VendorTreeNotifiedImprisonmentYears() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_WasInParty() { }

}

