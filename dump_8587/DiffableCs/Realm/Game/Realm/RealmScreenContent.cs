namespace Game.Realm;

public class RealmScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private KeyboardMouseRealmScreenContent <KeyboardMouse>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private TouchRealmScreenContent <Touch>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private AssetReference _scene; //Field offset: 0x28
	[SerializeField]
	private AssetReferenceT<VolumeProfile> _volumeProfile; //Field offset: 0x30
	[SerializeField]
	private Bank _realmBank; //Field offset: 0x38
	[SerializeField]
	private AssetReferenceT<RealmAdditionalMarkersView> _membersMarkerView; //Field offset: 0x40
	[SerializeField]
	private AssetReferenceT<RealmSectorMarkerView> _sectorMarkerView; //Field offset: 0x48
	[SerializeField]
	private AssetReferenceT<RealmLocationMarkerView> _locationMarkerView; //Field offset: 0x50
	[SerializeField]
	private AssetReferenceT<RealmHomeMarkerView> _homeMarkerView; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private RealmLocalizationKeys <LocalizationKeys>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private SettlementBuildingViewDescriptions <SettlementBuildingViewDescriptions>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private RealmGridViewDescriptions <RealmGridViewDescriptions>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private SceneContent<RealmScreenView> <Scene>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private NotInstantiateLoadedContent<VolumeProfile> <VolumeProfile>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private SoundBankContent <RealmBankContent>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmAdditionalMarkersView> <MembersMarkerView>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmSectorMarkerView> <SectorMarkerView>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmLocationMarkerView> <LocationMarkerView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private PooledLoadedComponentContent<RealmHomeMarkerView> <HomeMarkerView>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private SettlementNameViewDescription <SettlementNameViewDescription>k__BackingField; //Field offset: 0xB0

	public private PooledLoadedComponentContent<RealmHomeMarkerView> HomeMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private KeyboardMouseRealmScreenContent KeyboardMouse
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmLocalizationKeys LocalizationKeys
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<RealmLocationMarkerView> LocationMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PooledLoadedComponentContent<RealmAdditionalMarkersView> MembersMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SoundBankContent RealmBankContent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RealmGridViewDescriptions RealmGridViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SceneContent<RealmScreenView> Scene
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<RealmSectorMarkerView> SectorMarkerView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SettlementBuildingViewDescriptions SettlementBuildingViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SettlementNameViewDescription SettlementNameViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TouchRealmScreenContent Touch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotInstantiateLoadedContent<VolumeProfile> VolumeProfile
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public RealmScreenContent() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmHomeMarkerView> get_HomeMarkerView() { }

	[CompilerGenerated]
	public KeyboardMouseRealmScreenContent get_KeyboardMouse() { }

	[CompilerGenerated]
	public RealmLocalizationKeys get_LocalizationKeys() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmLocationMarkerView> get_LocationMarkerView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmAdditionalMarkersView> get_MembersMarkerView() { }

	[CompilerGenerated]
	public SoundBankContent get_RealmBankContent() { }

	[CompilerGenerated]
	public RealmGridViewDescriptions get_RealmGridViewDescriptions() { }

	[CompilerGenerated]
	public SceneContent<RealmScreenView> get_Scene() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<RealmSectorMarkerView> get_SectorMarkerView() { }

	[CompilerGenerated]
	public SettlementBuildingViewDescriptions get_SettlementBuildingViewDescriptions() { }

	[CompilerGenerated]
	public SettlementNameViewDescription get_SettlementNameViewDescription() { }

	[CompilerGenerated]
	public TouchRealmScreenContent get_Touch() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<VolumeProfile> get_VolumeProfile() { }

	[CompilerGenerated]
	private void set_HomeMarkerView(PooledLoadedComponentContent<RealmHomeMarkerView> value) { }

	[CompilerGenerated]
	private void set_KeyboardMouse(KeyboardMouseRealmScreenContent value) { }

	[CompilerGenerated]
	private void set_LocalizationKeys(RealmLocalizationKeys value) { }

	[CompilerGenerated]
	private void set_LocationMarkerView(PooledLoadedComponentContent<RealmLocationMarkerView> value) { }

	[CompilerGenerated]
	private void set_MembersMarkerView(PooledLoadedComponentContent<RealmAdditionalMarkersView> value) { }

	[CompilerGenerated]
	private void set_RealmBankContent(SoundBankContent value) { }

	[CompilerGenerated]
	private void set_RealmGridViewDescriptions(RealmGridViewDescriptions value) { }

	[CompilerGenerated]
	private void set_Scene(SceneContent<RealmScreenView> value) { }

	[CompilerGenerated]
	private void set_SectorMarkerView(PooledLoadedComponentContent<RealmSectorMarkerView> value) { }

	[CompilerGenerated]
	private void set_SettlementBuildingViewDescriptions(SettlementBuildingViewDescriptions value) { }

	[CompilerGenerated]
	private void set_SettlementNameViewDescription(SettlementNameViewDescription value) { }

	[CompilerGenerated]
	private void set_Touch(TouchRealmScreenContent value) { }

	[CompilerGenerated]
	private void set_VolumeProfile(NotInstantiateLoadedContent<VolumeProfile> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

