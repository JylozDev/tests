namespace Utils.UiState;

public abstract class StateElementBase : MonoBehaviour
{
	[SerializeField]
	private int _state; //Field offset: 0x20
	[Obsolete("fix in TPSO-56783")]
	[SerializeField]
	private bool _isLocked; //Field offset: 0x24

	public abstract int MaxState
	{
		 get { } //Length: 0
	}

	public override int State
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public abstract string StateName
	{
		 get { } //Length: 0
	}

	protected StateElementBase() { }

	public abstract void ApplyStateToTarget(int index) { }

	public abstract void ApplyStateToTarget(string stateName) { }

	public abstract int get_MaxState() { }

	public override int get_State() { }

	public abstract string get_StateName() { }

	public abstract bool IsStatesExists() { }

	public override void set_State(int value) { }

	[Obsolete("fix in TPSO-56783")]
	protected private void SetLocked(bool isLocked) { }

	public abstract void SetState(string stateName) { }

	public abstract void TakeTargetToState(int index) { }

	public abstract void TakeTargetToState(string stateName) { }

}

