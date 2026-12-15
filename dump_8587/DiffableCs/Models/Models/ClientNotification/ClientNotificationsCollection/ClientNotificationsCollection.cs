namespace Models.ClientNotification.ClientNotificationsCollection;

[DefaultMember("Item")]
public class ClientNotificationsCollection : IClientNotificationsCollection
{
	private readonly List<ClientNotification> _notifications; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 60
	}

	public override ClientNotification Item
	{
		 get { } //Length: 81
	}

	public ClientNotificationsCollection() { }

	public override void Add(ClientNotification notification) { }

	public override void Clear() { }

	public override int get_Count() { }

	public override ClientNotification get_Item(int index) { }

}

