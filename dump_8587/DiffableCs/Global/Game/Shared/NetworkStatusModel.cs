namespace Game.Shared;

public class NetworkStatusModel
{
	[CompilerGenerated]
	private bool <NeedSendReadyMessage>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private INetworkCommand <Command>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private NetworkStep <Step>k__BackingField; //Field offset: 0x20
	public bool IsStartGameResolved; //Field offset: 0x24
	public bool WaitMainMenuInput; //Field offset: 0x25
	public bool NeedGoToMainMenu; //Field offset: 0x26
	public bool NeedShowRealmSystemRequirementsDialog; //Field offset: 0x27
	[Obsolete("Use only for cheats")]
	public bool CheatActivated; //Field offset: 0x28
	[CompilerGenerated]
	private RegionClusterDescription <Region>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private NetworkSendMessage <NetworkSendMessage>k__BackingField; //Field offset: 0x38

	public private INetworkCommand Command
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsEmpty
	{
		 get { } //Length: 9
	}

	public bool IsSendingMessage
	{
		 get { } //Length: 51
	}

	public bool NeedSendReadyMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private NetworkSendMessage NetworkSendMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RegionClusterDescription Region
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NetworkStep Step
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public NetworkStatusModel() { }

	public void ClearCommand() { }

	[CompilerGenerated]
	public INetworkCommand get_Command() { }

	public bool get_IsEmpty() { }

	public bool get_IsSendingMessage() { }

	[CompilerGenerated]
	public bool get_NeedSendReadyMessage() { }

	[CompilerGenerated]
	public NetworkSendMessage get_NetworkSendMessage() { }

	[CompilerGenerated]
	public RegionClusterDescription get_Region() { }

	[CompilerGenerated]
	public NetworkStep get_Step() { }

	public void MessageSended() { }

	public void NewRegion(RegionClusterDescription region) { }

	public void SendMessage(NetworkSendMessage networkSendMessage) { }

	[CompilerGenerated]
	private void set_Command(INetworkCommand value) { }

	[CompilerGenerated]
	public void set_NeedSendReadyMessage(bool value) { }

	[CompilerGenerated]
	private void set_NetworkSendMessage(NetworkSendMessage value) { }

	[CompilerGenerated]
	private void set_Region(RegionClusterDescription value) { }

	[CompilerGenerated]
	public void set_Step(NetworkStep value) { }

	public void SetCommand(INetworkCommand command) { }

}

