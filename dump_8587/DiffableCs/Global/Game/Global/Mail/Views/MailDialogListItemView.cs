namespace Game.Global.Mail.Views;

public class MailDialogListItemView : MonoBehaviour
{
	internal enum ExpirationState : int
	{
		Normal = 0,
		ExpiringSoon = 1,
	}

	internal enum StatusState : int
	{
		Unread = 0,
		Read = 1,
		Selected = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Select>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<MailRealmState> <RealmStateValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<StatusState> <StatusStateValue>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <TitleText>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ExpirationState> <ExpirationStateValue>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <ExpirationTimer>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<TimeSpan> <ReceivedTime>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <UnreadIndicatorView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Transform <ItemsContainer>k__BackingField; //Field offset: 0x60

	public private EnumStateElement<ExpirationState> ExpirationStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> ExpirationTimer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform ItemsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<MailRealmState> RealmStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<TimeSpan> ReceivedTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Select
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<StatusState> StatusStateValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent TitleText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NewContentIndicatorView UnreadIndicatorView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MailDialogListItemView() { }

	[CompilerGenerated]
	public EnumStateElement<ExpirationState> get_ExpirationStateValue() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_ExpirationTimer() { }

	[CompilerGenerated]
	public Transform get_ItemsContainer() { }

	[CompilerGenerated]
	public EnumStateElement<MailRealmState> get_RealmStateValue() { }

	[CompilerGenerated]
	public TextLabel<TimeSpan> get_ReceivedTime() { }

	[CompilerGenerated]
	public CompositeButtonView get_Select() { }

	[CompilerGenerated]
	public EnumStateElement<StatusState> get_StatusStateValue() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_TitleText() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_UnreadIndicatorView() { }

	[CompilerGenerated]
	private void set_ExpirationStateValue(EnumStateElement<ExpirationState> value) { }

	[CompilerGenerated]
	private void set_ExpirationTimer(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_ItemsContainer(Transform value) { }

	[CompilerGenerated]
	private void set_RealmStateValue(EnumStateElement<MailRealmState> value) { }

	[CompilerGenerated]
	private void set_ReceivedTime(TextLabel<TimeSpan> value) { }

	[CompilerGenerated]
	private void set_Select(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_StatusStateValue(EnumStateElement<StatusState> value) { }

	[CompilerGenerated]
	private void set_TitleText(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_UnreadIndicatorView(NewContentIndicatorView value) { }

}

