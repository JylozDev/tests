namespace Game.Global.Clan.ClanSettings;

public class InputFieldWithLimitCounterView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private InputFieldView <InputField>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _characterCounter; //Field offset: 0x28
	private int _characterLimit; //Field offset: 0x30
	private int _previousCount; //Field offset: 0x34

	public private InputFieldView InputField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InputFieldWithLimitCounterView() { }

	[CompilerGenerated]
	public InputFieldView get_InputField() { }

	[CompilerGenerated]
	private void set_InputField(InputFieldView value) { }

	public void SetCharacterLimit(int value) { }

	private void Update() { }

}

