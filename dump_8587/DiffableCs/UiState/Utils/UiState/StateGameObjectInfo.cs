namespace Utils.UiState;

public class StateGameObjectInfo : StateInfo<GameObject>
{
	[SerializeField]
	private bool _active; //Field offset: 0x18

	public bool Active
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public StateGameObjectInfo() { }

	public virtual void Apply(GameObject target) { }

	public bool get_Active() { }

	public void set_Active(bool value) { }

	public virtual void Take(GameObject target) { }

}

