namespace Game.Battle.Taxes.Dialog;

public class TaxCollectionDialogStates
{
	internal enum NotificationState : int
	{
		NoNotification = 0,
		HasNotification = 1,
	}

	internal enum TaxAvailability : int
	{
		NoTaxes = 0,
		HasTaxes = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private StateGroup <TabsStateGroup>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[EnumInfo(typeof(TaxAvailability))]
	[SerializeField]
	private EnumStateElement<TaxAvailability> <TaxesState>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[EnumInfo(typeof(NotificationState))]
	[SerializeField]
	private EnumStateElement<NotificationState> <SettlementNotificationState>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[EnumInfo(typeof(NotificationState))]
	[SerializeField]
	private EnumStateElement<NotificationState> <ClanNotificationState>k__BackingField; //Field offset: 0x28

	public private EnumStateElement<NotificationState> ClanNotificationState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<NotificationState> SettlementNotificationState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateGroup TabsStateGroup
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<TaxAvailability> TaxesState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TaxCollectionDialogStates() { }

	[CompilerGenerated]
	public EnumStateElement<NotificationState> get_ClanNotificationState() { }

	[CompilerGenerated]
	public EnumStateElement<NotificationState> get_SettlementNotificationState() { }

	[CompilerGenerated]
	public StateGroup get_TabsStateGroup() { }

	[CompilerGenerated]
	public EnumStateElement<TaxAvailability> get_TaxesState() { }

	[CompilerGenerated]
	private void set_ClanNotificationState(EnumStateElement<NotificationState> value) { }

	[CompilerGenerated]
	private void set_SettlementNotificationState(EnumStateElement<NotificationState> value) { }

	[CompilerGenerated]
	private void set_TabsStateGroup(StateGroup value) { }

	[CompilerGenerated]
	private void set_TaxesState(EnumStateElement<TaxAvailability> value) { }

}

