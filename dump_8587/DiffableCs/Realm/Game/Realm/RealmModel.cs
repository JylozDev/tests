namespace Game.Realm;

public class RealmModel
{
	[CompilerGenerated]
	private RealmSelection <Selection>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private RealmSelection <QuickAccessSelection>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RealmSelection <HoverSelection>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private RealmSelection <AttentionSelection>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsAttentionMarkerHighlighted>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private RealmSelection <NearestCameraSelection>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InputModel <OpenSideMenuDialogInputModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly InputModel <OpenClanShowdownInputModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly InputModel <OpenChatInputModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private RealmSelection <TriggerSelection>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsTriggeredByQuickAccess>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly MapCameraModel <MapCameraModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly InfoPanelDialogModel <InfoPanelDialogModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly TooltipModel <TooltipModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly BuySettlementDialogModel <BuySettlementDialogModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly ConquestSectorDialogModel <ConquestSectorDialogModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IconNotificationModel <TaxesIconNotificationModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly ConfiscationPopupModel <ConfiscationPopupModel>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly RealmMapOwnershipChangesModel <OwnershipChangesModel>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly RealmMapMarkersModel <MarkersModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly HashSet<SectorDescription> <BurnedSectors>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Sector", "Settlement"})]
	private readonly HashSet<ValueTuple`2<SectorDescription, SettlementDescription>> <BurnedSettlements>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly RealmDetailModel <GlobalRealmDetailModel>k__BackingField; //Field offset: 0xC0

	public RealmSelection AttentionSelection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public HashSet<SectorDescription> BurnedSectors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Sector", "Settlement"})]
	public HashSet<ValueTuple`2<SectorDescription, SettlementDescription>> BurnedSettlements
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BuySettlementDialogModel BuySettlementDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ConfiscationPopupModel ConfiscationPopupModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ConquestSectorDialogModel ConquestSectorDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmDetailModel GlobalRealmDetailModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmSelection HoverSelection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InfoPanelDialogModel InfoPanelDialogModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsAttentionMarkerHighlighted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsTriggeredByQuickAccess
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public MapCameraModel MapCameraModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmMapMarkersModel MarkersModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CanBeNull]
	public RealmSelection NearestCameraSelection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InputModel OpenChatInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InputModel OpenClanShowdownInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InputModel OpenSideMenuDialogInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmMapOwnershipChangesModel OwnershipChangesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RealmSelection QuickAccessSelection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealmSelection Selection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IconNotificationModel TaxesIconNotificationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TooltipModel TooltipModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmSelection TriggerSelection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealmModel() { }

	[CompilerGenerated]
	public RealmSelection get_AttentionSelection() { }

	[CompilerGenerated]
	public HashSet<SectorDescription> get_BurnedSectors() { }

	[CompilerGenerated]
	public HashSet<ValueTuple`2<SectorDescription, SettlementDescription>> get_BurnedSettlements() { }

	[CompilerGenerated]
	public BuySettlementDialogModel get_BuySettlementDialogModel() { }

	[CompilerGenerated]
	public ConfiscationPopupModel get_ConfiscationPopupModel() { }

	[CompilerGenerated]
	public ConquestSectorDialogModel get_ConquestSectorDialogModel() { }

	[CompilerGenerated]
	public RealmDetailModel get_GlobalRealmDetailModel() { }

	[CompilerGenerated]
	public RealmSelection get_HoverSelection() { }

	[CompilerGenerated]
	public InfoPanelDialogModel get_InfoPanelDialogModel() { }

	[CompilerGenerated]
	public bool get_IsAttentionMarkerHighlighted() { }

	[CompilerGenerated]
	public bool get_IsTriggeredByQuickAccess() { }

	[CompilerGenerated]
	public MapCameraModel get_MapCameraModel() { }

	[CompilerGenerated]
	public RealmMapMarkersModel get_MarkersModel() { }

	[CompilerGenerated]
	public RealmSelection get_NearestCameraSelection() { }

	[CompilerGenerated]
	public InputModel get_OpenChatInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenClanShowdownInputModel() { }

	[CompilerGenerated]
	public InputModel get_OpenSideMenuDialogInputModel() { }

	[CompilerGenerated]
	public RealmMapOwnershipChangesModel get_OwnershipChangesModel() { }

	[CompilerGenerated]
	public RealmSelection get_QuickAccessSelection() { }

	[CompilerGenerated]
	public RealmSelection get_Selection() { }

	[CompilerGenerated]
	public IconNotificationModel get_TaxesIconNotificationModel() { }

	[CompilerGenerated]
	public TooltipModel get_TooltipModel() { }

	[CompilerGenerated]
	public RealmSelection get_TriggerSelection() { }

	[CompilerGenerated]
	public void set_AttentionSelection(RealmSelection value) { }

	[CompilerGenerated]
	public void set_HoverSelection(RealmSelection value) { }

	[CompilerGenerated]
	public void set_IsAttentionMarkerHighlighted(bool value) { }

	[CompilerGenerated]
	public void set_IsTriggeredByQuickAccess(bool value) { }

	[CompilerGenerated]
	public void set_NearestCameraSelection(RealmSelection value) { }

	[CompilerGenerated]
	public void set_QuickAccessSelection(RealmSelection value) { }

	[CompilerGenerated]
	public void set_Selection(RealmSelection value) { }

	[CompilerGenerated]
	public void set_TriggerSelection(RealmSelection value) { }

}

