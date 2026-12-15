namespace Game.Global.VoiceChat;

public class VoiceChatRoomConnectionModel
{
	[CompilerGenerated]
	private bool <IsConnected>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <NeedReconnect>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private bool <IsRequesting>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private float <CooldownEndTime>k__BackingField; //Field offset: 0x14

	public float CooldownEndTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public bool IsConnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsRequesting
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool NeedReconnect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public VoiceChatRoomConnectionModel() { }

	public bool CanDispose() { }

	public bool CanJoin() { }

	public bool CanLeave() { }

	private bool CanRequest() { }

	[CompilerGenerated]
	public float get_CooldownEndTime() { }

	[CompilerGenerated]
	public bool get_IsConnected() { }

	[CompilerGenerated]
	public bool get_IsRequesting() { }

	[CompilerGenerated]
	public bool get_NeedReconnect() { }

	[CompilerGenerated]
	public void set_CooldownEndTime(float value) { }

	[CompilerGenerated]
	public void set_IsConnected(bool value) { }

	[CompilerGenerated]
	public void set_IsRequesting(bool value) { }

	[CompilerGenerated]
	public void set_NeedReconnect(bool value) { }

}

