namespace Utils.UiState;

public abstract class StateElement : StateElementBase<TStateInfo>
{
	[SerializeField]
	private TTarget _target; //Field offset: 0x0
	private bool _wasApplied; //Field offset: 0x0

	public virtual int State
	{
		 get { } //Length: 22
		 set { } //Length: 188
	}

	public TTarget Target
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	protected StateElement`2() { }

	public virtual void ApplyStateToTarget(int index) { }

	public virtual void ApplyStateToTarget(string stateName) { }

	public void ApplyStateToTarget(string stateName, TTarget target) { }

	public virtual int get_State() { }

	public TTarget get_Target() { }

	public virtual void set_State(int value) { }

	public void set_Target(TTarget value) { }

	public virtual void TakeTargetToState(int index) { }

	public virtual void TakeTargetToState(string stateName) { }

	public void TakeTargetToState(string stateName, TTarget target) { }

}

