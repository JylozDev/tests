namespace UI;

public class StepperView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <FirstButton>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <SecondButton>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x30
	[SerializeField]
	private StateGroup _interactableStateGroup; //Field offset: 0x38

	public private CompositeButtonView FirstButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView SecondButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StepperView() { }

	[CompilerGenerated]
	public CompositeButtonView get_FirstButton() { }

	[CompilerGenerated]
	public CompositeButtonView get_SecondButton() { }

	[CompilerGenerated]
	private void set_FirstButton(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_SecondButton(CompositeButtonView value) { }

	public void SetInteractable(bool isInteractable) { }

	public void SetText(string value) { }

}

