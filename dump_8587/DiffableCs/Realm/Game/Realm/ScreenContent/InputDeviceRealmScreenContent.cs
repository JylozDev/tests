namespace Game.Realm.ScreenContent;

public abstract class InputDeviceRealmScreenContent : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReference _topRealmUiView; //Field offset: 0x18
	[SerializeField]
	private AssetReference _realmInfoPanelGlobalMapView; //Field offset: 0x20
	[SerializeField]
	private AssetReference _buySettlementDialogView; //Field offset: 0x28
	[SerializeField]
	private AssetReference _conquestSectorDialogView; //Field offset: 0x30
	[SerializeField]
	private AssetReference _conquestCentralSectorDialogView; //Field offset: 0x38
	[SerializeField]
	private AssetReference _protectionScheduleTimePanelView; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private MapCameraSettingsViewDescription <MapCameraSettingsViewDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private CachedLoadedComponentContent<TopRealmUiView> <TopRealmUiView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private CachedLoadedComponentContent<RealmInfoPanelDialogView> <RealmInfoPanelView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private CachedLoadedComponentContent<BuySettlementView> <BuySettlementView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private CachedLoadedComponentContent<ConquestSectorDialogView> <ConquestSectorDialogView>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private CachedLoadedComponentContent<ConquestSectorDialogView> <ConquestCentralSectorDialogView>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private PooledLoadedComponentContent<ProtectionScheduleTimePanelView> <ProtectionScheduleTimePanelView>k__BackingField; //Field offset: 0x78

	public private CachedLoadedComponentContent<BuySettlementView> BuySettlementView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CachedLoadedComponentContent<ConquestSectorDialogView> ConquestCentralSectorDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CachedLoadedComponentContent<ConquestSectorDialogView> ConquestSectorDialogView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MapCameraSettingsViewDescription MapCameraSettingsViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ProtectionScheduleTimePanelView> ProtectionScheduleTimePanelView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CachedLoadedComponentContent<RealmInfoPanelDialogView> RealmInfoPanelView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CachedLoadedComponentContent<TopRealmUiView> TopRealmUiView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected InputDeviceRealmScreenContent() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<BuySettlementView> get_BuySettlementView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ConquestSectorDialogView> get_ConquestCentralSectorDialogView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<ConquestSectorDialogView> get_ConquestSectorDialogView() { }

	[CompilerGenerated]
	public MapCameraSettingsViewDescription get_MapCameraSettingsViewDescription() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ProtectionScheduleTimePanelView> get_ProtectionScheduleTimePanelView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<RealmInfoPanelDialogView> get_RealmInfoPanelView() { }

	[CompilerGenerated]
	public CachedLoadedComponentContent<TopRealmUiView> get_TopRealmUiView() { }

	protected override void InnerOnAfterDeserialize() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BuySettlementView(CachedLoadedComponentContent<BuySettlementView> value) { }

	[CompilerGenerated]
	private void set_ConquestCentralSectorDialogView(CachedLoadedComponentContent<ConquestSectorDialogView> value) { }

	[CompilerGenerated]
	private void set_ConquestSectorDialogView(CachedLoadedComponentContent<ConquestSectorDialogView> value) { }

	[CompilerGenerated]
	private void set_MapCameraSettingsViewDescription(MapCameraSettingsViewDescription value) { }

	[CompilerGenerated]
	private void set_ProtectionScheduleTimePanelView(PooledLoadedComponentContent<ProtectionScheduleTimePanelView> value) { }

	[CompilerGenerated]
	private void set_RealmInfoPanelView(CachedLoadedComponentContent<RealmInfoPanelDialogView> value) { }

	[CompilerGenerated]
	private void set_TopRealmUiView(CachedLoadedComponentContent<TopRealmUiView> value) { }

}

