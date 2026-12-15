namespace UI;

public class ToggleStateView : MonoBehaviour
{
	private const int _inactive = 0; //Field offset: 0x0
	private const int _active = 1; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private GameObject <Container>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <ButtonView>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private StateGroup _stateGroup; //Field offset: 0x30

	public private CompositeButtonView ButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject Container
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsClicked
	{
		 get { } //Length: 29
	}

	public bool IsTriggered
	{
		 get { } //Length: 48
	}

	public ToggleStateView() { }

	[CompilerGenerated]
	public CompositeButtonView get_ButtonView() { }

	[CompilerGenerated]
	public GameObject get_Container() { }

	public bool get_IsClicked() { }

	public bool get_IsTriggered() { }

	[CompilerGenerated]
	private void set_ButtonView(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Container(GameObject value) { }

	public void SetInteractable(bool isInteractable) { }

	public void SetToggleActive(bool isActive) { }

	public void SetToggleNextState() { }

}

