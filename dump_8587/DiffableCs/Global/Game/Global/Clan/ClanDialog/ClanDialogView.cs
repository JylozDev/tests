namespace Game.Global.Clan.ClanDialog;

public class ClanDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CloseButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<TabView`1<ClanTabs>> <Tabs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private List<TabView`1<ClanMembersTabs>> <MembersTabs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GameObject[] <RequestsNotifications>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ClanCardInfoView <CardInfo>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ClanFinancesView <Finances>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Transform <EventsContainer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32, Int32> <ParticipantsCount>k__BackingField; //Field offset: 0x58
	[SerializeField]
	private StateGroup _hasEventsState; //Field offset: 0x60
	[CompilerGenerated]
	[Header("Containers")]
	[SerializeField]
	private ClanInfoContainerView <InfoContainer>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private ClanProtectionContainerView <ProtectionContainer>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private ClanParticipantsContainerView <ParticipantsContainer>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private ClanRequestsContainerView <RequestsContainer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private ClanAppointmentsContainer <AppointmentsContainer>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Header("Available by ranks")]
	[SerializeField]
	private GameObject <EditClan>k__BackingField; //Field offset: 0x90

	public private ClanAppointmentsContainer AppointmentsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanCardInfoView CardInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView CloseButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject EditClan
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform EventsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanFinancesView Finances
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanInfoContainerView InfoContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<TabView`1<ClanMembersTabs>> MembersTabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanParticipantsContainerView ParticipantsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32, Int32> ParticipantsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanProtectionContainerView ProtectionContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanRequestsContainerView RequestsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private GameObject[] RequestsNotifications
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<TabView`1<ClanTabs>> Tabs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanDialogView() { }

	[CompilerGenerated]
	public ClanAppointmentsContainer get_AppointmentsContainer() { }

	[CompilerGenerated]
	public ClanCardInfoView get_CardInfo() { }

	[CompilerGenerated]
	public CompositeButtonView get_CloseButton() { }

	[CompilerGenerated]
	public GameObject get_EditClan() { }

	[CompilerGenerated]
	public Transform get_EventsContainer() { }

	[CompilerGenerated]
	public ClanFinancesView get_Finances() { }

	[CompilerGenerated]
	public ClanInfoContainerView get_InfoContainer() { }

	[CompilerGenerated]
	public List<TabView`1<ClanMembersTabs>> get_MembersTabs() { }

	[CompilerGenerated]
	public ClanParticipantsContainerView get_ParticipantsContainer() { }

	[CompilerGenerated]
	public TextLabel<Int32, Int32> get_ParticipantsCount() { }

	[CompilerGenerated]
	public ClanProtectionContainerView get_ProtectionContainer() { }

	[CompilerGenerated]
	public ClanRequestsContainerView get_RequestsContainer() { }

	[CompilerGenerated]
	public GameObject[] get_RequestsNotifications() { }

	[CompilerGenerated]
	public List<TabView`1<ClanTabs>> get_Tabs() { }

	[CompilerGenerated]
	private void set_AppointmentsContainer(ClanAppointmentsContainer value) { }

	[CompilerGenerated]
	private void set_CardInfo(ClanCardInfoView value) { }

	[CompilerGenerated]
	private void set_CloseButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_EditClan(GameObject value) { }

	[CompilerGenerated]
	private void set_EventsContainer(Transform value) { }

	[CompilerGenerated]
	private void set_Finances(ClanFinancesView value) { }

	[CompilerGenerated]
	private void set_InfoContainer(ClanInfoContainerView value) { }

	[CompilerGenerated]
	private void set_MembersTabs(List<TabView`1<ClanMembersTabs>> value) { }

	[CompilerGenerated]
	private void set_ParticipantsContainer(ClanParticipantsContainerView value) { }

	[CompilerGenerated]
	private void set_ParticipantsCount(TextLabel<Int32, Int32> value) { }

	[CompilerGenerated]
	private void set_ProtectionContainer(ClanProtectionContainerView value) { }

	[CompilerGenerated]
	private void set_RequestsContainer(ClanRequestsContainerView value) { }

	[CompilerGenerated]
	private void set_RequestsNotifications(GameObject[] value) { }

	[CompilerGenerated]
	private void set_Tabs(List<TabView`1<ClanTabs>> value) { }

	public void SetHasEvents(bool value) { }

}

