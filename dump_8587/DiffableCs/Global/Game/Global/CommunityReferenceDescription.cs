namespace Game.Global;

public class CommunityReferenceDescription : ScriptableObject
{
	private const string _missingRefValue = "https://kefirgames.com/"; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <JoinDiscord>k__BackingField; //Field offset: 0x18
	[SerializeField]
	private string _telegramReference; //Field offset: 0x20
	[SerializeField]
	private string _discordReference; //Field offset: 0x28

	public string Discord
	{
		 get { } //Length: 69
	}

	public private LocalizedString JoinDiscord
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string Telegram
	{
		 get { } //Length: 69
	}

	public CommunityReferenceDescription() { }

	public string get_Discord() { }

	[CompilerGenerated]
	public LocalizedString get_JoinDiscord() { }

	public string get_Telegram() { }

	[CompilerGenerated]
	private void set_JoinDiscord(LocalizedString value) { }

}

