namespace Game.Global.Clan.ClanDialog;

public class ClanRequestsContainerView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private Transform <ScrollContent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Notification>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private GameObject <NotificationContainer>k__BackingField; //Field offset: 0x30

	private LocalizeStringEvent Notification
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private GameObject NotificationContainer
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform ScrollContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanRequestsContainerView() { }

	[CompilerGenerated]
	private LocalizeStringEvent get_Notification() { }

	[CompilerGenerated]
	private GameObject get_NotificationContainer() { }

	[CompilerGenerated]
	public Transform get_ScrollContent() { }

	public void HideNotification() { }

	[CompilerGenerated]
	private void set_Notification(LocalizeStringEvent value) { }

	[CompilerGenerated]
	private void set_NotificationContainer(GameObject value) { }

	[CompilerGenerated]
	private void set_ScrollContent(Transform value) { }

	public void ShowNotification(LocalizedString notification) { }

}

