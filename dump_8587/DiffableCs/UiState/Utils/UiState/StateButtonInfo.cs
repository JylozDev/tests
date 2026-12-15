namespace Utils.UiState;

public class StateButtonInfo : StateBehaviourInfoBase<Button>
{
	[SerializeField]
	private bool _interactable; //Field offset: 0x20

	public bool Interactable
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public StateButtonInfo() { }

	public virtual void Apply(Button target) { }

	public bool get_Interactable() { }

	public void set_Interactable(bool value) { }

	public virtual void Take(Button target) { }

}

