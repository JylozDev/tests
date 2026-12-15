namespace Game.Global.Clan.ClanSettings;

public class InputFieldWithErrorView : MonoBehaviour
{
	internal enum InputFieldState : int
	{
		Default = 0,
		Active = 1,
		Error = 2,
		Correct = 3,
		Locked = 4,
	}

	[CompilerGenerated]
	[SerializeField]
	private InputFieldView <InputField>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _tip; //Field offset: 0x28
	[EnumInfo(typeof(InputFieldState))]
	[SerializeField]
	private EnumStateElement<InputFieldState> _state; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizeStringEvent <Placeholder>k__BackingField; //Field offset: 0x38

	public private InputFieldView InputField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizeStringEvent Placeholder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InputFieldWithErrorView() { }

	public void ClearInput() { }

	[CompilerGenerated]
	public InputFieldView get_InputField() { }

	[CompilerGenerated]
	public LocalizeStringEvent get_Placeholder() { }

	[CompilerGenerated]
	private void set_InputField(InputFieldView value) { }

	[CompilerGenerated]
	private void set_Placeholder(LocalizeStringEvent value) { }

	public void SetState(InputFieldState state) { }

	public void SetTip(IText tip) { }

}

