namespace ClientCore.ReadyForUpdates;

public class SendReadyForUpdatesUpdater
{
	private readonly Action<IMessage> _send; //Field offset: 0x10
	private readonly ReadyForUpdatesModel _readyForUpdatesModel; //Field offset: 0x18
	private readonly ReadyForUpdatesMessage _message; //Field offset: 0x20

	public SendReadyForUpdatesUpdater(Action<IMessage> send, ReadyForUpdatesModel readyForUpdatesModel) { }

	public void Update() { }

}

