namespace Models.Messages.Clan;

public class PublishAnnouncementClanMessage : Message
{
	private readonly IPrimitiveData<String> _announcement; //Field offset: 0x20

	public string Announcement
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public PublishAnnouncementClanMessage(string announcement) { }

	public PublishAnnouncementClanMessage() { }

	public string get_Announcement() { }

	public virtual string get_Type() { }

}

