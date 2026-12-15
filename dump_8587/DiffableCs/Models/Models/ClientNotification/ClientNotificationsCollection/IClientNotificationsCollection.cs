namespace Models.ClientNotification.ClientNotificationsCollection;

[DefaultMember("Item")]
public interface IClientNotificationsCollection
{

	public int Count
	{
		 get { } //Length: 0
	}

	public ClientNotification Item
	{
		 get { } //Length: 0
	}

	public void Add(ClientNotification notification) { }

	public void Clear() { }

	public int get_Count() { }

	public ClientNotification get_Item(int index) { }

}

