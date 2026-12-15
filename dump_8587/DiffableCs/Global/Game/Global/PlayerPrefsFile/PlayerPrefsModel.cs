namespace Game.Global.PlayerPrefsFile;

public class PlayerPrefsModel : SerializedModel<PlayerPrefsData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PlayerPrefsData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal PlayerPrefsData <.ctor>b__0_0() { }

	}

	[CompilerGenerated]
	private readonly UnlockedSkinsPrefsModel <UnlockedSkinsPrefsModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <InitialResetCheckWasPerformed>k__BackingField; //Field offset: 0x38

	public bool CanShowConfiscationPopup
	{
		 get { } //Length: 85
	}

	public long ClanAppointmentClickTs
	{
		 get { } //Length: 82
		 set { } //Length: 100
	}

	public long ClanProtectionClickTs
	{
		 get { } //Length: 82
		 set { } //Length: 100
	}

	public long ClanRequestsClickTs
	{
		 get { } //Length: 79
		 set { } //Length: 97
	}

	public int ConfiscationLastRealmId
	{
		 get { } //Length: 82
		 set { } //Length: 99
	}

	public string DebugName
	{
		 get { } //Length: 44
	}

	public bool HasVendorTreeNewNodes
	{
		 get { } //Length: 86
	}

	public private bool InitialResetCheckWasPerformed
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsNeedShowEarlyBuildMenuPopup
	{
		 get { } //Length: 82
	}

	public bool IsObjectivesPanelVisible
	{
		 get { } //Length: 82
		 set { } //Length: 101
	}

	public bool IsSoloEasyModeSelected
	{
		 get { } //Length: 82
	}

	public string LastClanTag
	{
		 get { } //Length: 79
		 set { } //Length: 97
	}

	public long LastShowConfiscationNotificationTime
	{
		 get { } //Length: 82
		 set { } //Length: 104
	}

	public long LastShowConfiscationPopupTime
	{
		 get { } //Length: 82
		 set { } //Length: 104
	}

	public bool NeedShowClanBattleEnter
	{
		 get { } //Length: 82
	}

	public ListData<RevealContainerPrefsData> RevealContainers
	{
		 get { } //Length: 30
	}

	public TaxCollectionPrefsData TaxCollectionPrefsData
	{
		 get { } //Length: 27
	}

	public UnlockedSkinsPrefsModel UnlockedSkinsPrefsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEnumerable<String> VendorNewlyUnlockedItems
	{
		 get { } //Length: 30
	}

	public int VendorTreeNotifiedImprisonmentYears
	{
		 get { } //Length: 82
		 set { } //Length: 99
	}

	public bool WasInParty
	{
		 get { } //Length: 82
	}

	public PlayerPrefsModel() { }

	public void AcceptConfirmation(PlayerPrefsConfirmationFlag flag) { }

	public void AddAchievementStickerRevealed(string key) { }

	public void AddRealmSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription) { }

	public void AddVendorNewlyUnlockedItems(string vendorItem) { }

	public void AddVendorTreeNewNode(string nodeId) { }

	public void ClearPerRealmPrefs() { }

	public bool Deserialize(IValue value) { }

	public bool get_CanShowConfiscationPopup() { }

	public long get_ClanAppointmentClickTs() { }

	public long get_ClanProtectionClickTs() { }

	public long get_ClanRequestsClickTs() { }

	public int get_ConfiscationLastRealmId() { }

	public string get_DebugName() { }

	public bool get_HasVendorTreeNewNodes() { }

	[CompilerGenerated]
	private bool get_InitialResetCheckWasPerformed() { }

	public bool get_IsNeedShowEarlyBuildMenuPopup() { }

	public bool get_IsObjectivesPanelVisible() { }

	public bool get_IsSoloEasyModeSelected() { }

	public string get_LastClanTag() { }

	public long get_LastShowConfiscationNotificationTime() { }

	public long get_LastShowConfiscationPopupTime() { }

	public bool get_NeedShowClanBattleEnter() { }

	public ListData<RevealContainerPrefsData> get_RevealContainers() { }

	public TaxCollectionPrefsData get_TaxCollectionPrefsData() { }

	[CompilerGenerated]
	public UnlockedSkinsPrefsModel get_UnlockedSkinsPrefsModel() { }

	public IEnumerable<String> get_VendorNewlyUnlockedItems() { }

	public int get_VendorTreeNotifiedImprisonmentYears() { }

	public bool get_WasInParty() { }

	private IPrimitiveData<Boolean> GetConfirmationFlag(PlayerPrefsConfirmationFlag flag) { }

	public float GetLastRealmCameraDistance(float defaultDistance) { }

	public Vector3 GetLastRealmCameraPosition(Vector3 defaultPosition) { }

	public bool HasRealm(int realmId) { }

	public bool HasSeenRealmSector(SectorDescription sectorDescription) { }

	public bool HasSeenRealmSectorClan(SectorDescription sectorDescription, string clanId) { }

	public bool HasSeenRealmSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription) { }

	public bool IsAchievementStickerRevealed(string key) { }

	public bool IsConfirmationAccepted(PlayerPrefsConfirmationFlag flag) { }

	public bool IsNewReputationItem(ImprisonmentAwardItemDescription description) { }

	public bool IsVendorTreeNodeNew(string nodeId) { }

	public void MarkReputationItemSeen(ImprisonmentAwardItemDescription description) { }

	public void MarkWasInParty() { }

	public bool NeedPresentLocation(LocationDescription description) { }

	public void RemoveRealmSector(SectorDescription sectorDescription) { }

	public void RemoveRealmSettlement(SectorDescription sectorDescription, SettlementDescription settlementDescription) { }

	public void RemoveVendorNewlyUnlockedItems(string vendorItem) { }

	public void RemoveVendorTreeNewNode(string nodeId) { }

	private void Reset() { }

	public IValue Serialize() { }

	public void set_ClanAppointmentClickTs(long value) { }

	public void set_ClanProtectionClickTs(long value) { }

	public void set_ClanRequestsClickTs(long value) { }

	public void set_ConfiscationLastRealmId(int value) { }

	[CompilerGenerated]
	public void set_InitialResetCheckWasPerformed(bool value) { }

	public void set_IsObjectivesPanelVisible(bool value) { }

	public void set_LastClanTag(string value) { }

	public void set_LastShowConfiscationNotificationTime(long value) { }

	public void set_LastShowConfiscationPopupTime(long value) { }

	public void set_VendorTreeNotifiedImprisonmentYears(int value) { }

	public void SetEarlyBuildMenuPopupShown() { }

	public void SetLastRealmCamera(float distance, Vector3 position) { }

	public void SetLastRealmResidenceTime(long time) { }

	public void SetRealm(int realmId) { }

	public void SetRealmSectorClan(SectorDescription sectorDescription, string clanId) { }

	public void SetSkipConfiscationPopup(bool skip) { }

	public void SetSkipShowClanBattleEnter(bool skip) { }

	public void SetSoloEasyModeSelected(bool isSelected) { }

	public bool ShouldLoadLocationPresentation(LocationDescription description) { }

	private static bool TryMarkPresented(IPrimitiveData<Boolean> presented) { }

	public bool TryMarkPresentedCar(CarSlotDescription description) { }

	public bool TryMarkPresentedCompoundWall(CompoundWallDescription description) { }

	public bool TryMarkPresentedHelicopter(HelicopterSlotDescription description) { }

	public bool TryMarkPresentedLocations(LocationDescription description) { }

	public bool TryMarkPresentedMainBuilding(MainBuildingDescription description) { }

	public bool TryMarkPresentedOutbuilding(OutbuildingDescription description) { }

	public void TryResetByCreationTs(long creationTs) { }

}

