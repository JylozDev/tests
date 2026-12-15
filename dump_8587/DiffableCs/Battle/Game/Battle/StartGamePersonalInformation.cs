namespace Game.Battle;

public class StartGamePersonalInformation : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String> <IntroNumber>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String> <IntroNickname>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String> <IntroDate>k__BackingField; //Field offset: 0x30

	public private TextLabel<String> IntroDate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String> IntroNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<String> IntroNumber
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StartGamePersonalInformation() { }

	public void Disable() { }

	[CompilerGenerated]
	public TextLabel<String> get_IntroDate() { }

	[CompilerGenerated]
	public TextLabel<String> get_IntroNickname() { }

	[CompilerGenerated]
	public TextLabel<String> get_IntroNumber() { }

	[CompilerGenerated]
	private void set_IntroDate(TextLabel<String> value) { }

	[CompilerGenerated]
	private void set_IntroNickname(TextLabel<String> value) { }

	[CompilerGenerated]
	private void set_IntroNumber(TextLabel<String> value) { }

	public void UpdateText(string number, string nickname, string date) { }

}

