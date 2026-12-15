namespace Game.Global.Localization;

[CreateAssetMenu(fileName = "ModalDialogLocalization", menuName = "ScriptableObjects/Localizations/ModalDialogLocalization")]
public class ModalDialogLocalization : ScriptableObject
{
	[CompilerGenerated]
	[Header("Input Field")]
	[SerializeField]
	private Text <NicknameInputField>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <ClanInviteInputField>k__BackingField; //Field offset: 0x20

	public private Text ClanInviteInputField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text NicknameInputField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ModalDialogLocalization() { }

	[CompilerGenerated]
	public Text get_ClanInviteInputField() { }

	[CompilerGenerated]
	public Text get_NicknameInputField() { }

	[CompilerGenerated]
	private void set_ClanInviteInputField(Text value) { }

	[CompilerGenerated]
	private void set_NicknameInputField(Text value) { }

}

