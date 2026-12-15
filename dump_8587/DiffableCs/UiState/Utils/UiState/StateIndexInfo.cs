namespace Utils.UiState;

public class StateIndexInfo : StateInfo<StateElementBase>
{
	[SerializeField]
	private int _state; //Field offset: 0x18

	public int State
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public StateIndexInfo() { }

	public virtual void Apply(StateElementBase target) { }

	public int get_State() { }

	public void set_State(int value) { }

	public virtual void Take(StateElementBase target) { }

}

