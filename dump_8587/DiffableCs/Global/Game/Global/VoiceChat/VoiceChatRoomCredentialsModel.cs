namespace Game.Global.VoiceChat;

public class VoiceChatRoomCredentialsModel
{
	[CompilerGenerated]
	private string <RoomUrl>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <RoomToken>k__BackingField; //Field offset: 0x18

	public bool IsValid
	{
		 get { } //Length: 51
	}

	public private string RoomToken
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private string RoomUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VoiceChatRoomCredentialsModel() { }

	public void Clear() { }

	public bool get_IsValid() { }

	[CompilerGenerated]
	public string get_RoomToken() { }

	[CompilerGenerated]
	public string get_RoomUrl() { }

	public void Set(string roomUrl, string roomToken) { }

	[CompilerGenerated]
	private void set_RoomToken(string value) { }

	[CompilerGenerated]
	private void set_RoomUrl(string value) { }

}

