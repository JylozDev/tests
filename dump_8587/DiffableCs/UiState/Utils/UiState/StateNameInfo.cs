namespace Utils.UiState;

public class StateNameInfo : StateInfo<StateElementBase>
{
	[SerializeField]
	private string _stateName; //Field offset: 0x18

	public string StateName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public StateNameInfo() { }

	public virtual void Apply(StateElementBase target) { }

	public string get_StateName() { }

	public void set_StateName(string value) { }

	public virtual void Take(StateElementBase target) { }

}

