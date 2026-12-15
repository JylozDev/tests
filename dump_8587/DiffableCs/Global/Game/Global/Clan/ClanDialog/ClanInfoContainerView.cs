namespace Game.Global.Clan.ClanDialog;

public class ClanInfoContainerView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClanAnnouncementView <Announcement>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Int32> _launderingSpeed; //Field offset: 0x28

	public private ClanAnnouncementView Announcement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanInfoContainerView() { }

	[CompilerGenerated]
	public ClanAnnouncementView get_Announcement() { }

	[CompilerGenerated]
	private void set_Announcement(ClanAnnouncementView value) { }

	public void SetBonuses(int launderingSpeed) { }

}

