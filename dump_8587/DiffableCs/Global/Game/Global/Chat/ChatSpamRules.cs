namespace Game.Global.Chat;

public class ChatSpamRules
{
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x10
	private readonly List<String> _spamWords; //Field offset: 0x18
	private readonly List<Regex> _linkRegexes; //Field offset: 0x20
	private readonly StringBuilder _lettersBuilder; //Field offset: 0x28

	public ChatSpamRules(PublicIdModel publicIdModel) { }

	private bool ContainsLink(string message) { }

	private bool ContainsSpamWord(string message) { }

	public static string GetComparableText(string message) { }

	public bool IsForbidden(string message) { }

	public bool IsMyMessage(ChatMessageModel message) { }

	public static bool IsPlayerMessage(ChatMessageModel message) { }

	public static bool IsSameText(string comparableText, string message) { }

	private string KeepLettersAndDigits(string text) { }

	public void SetChatViewDescription(ChatViewDescription chatViewDescription) { }

}

