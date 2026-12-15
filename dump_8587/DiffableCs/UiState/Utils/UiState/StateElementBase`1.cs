namespace Utils.UiState;

public abstract class StateElementBase : StateElementBase
{
	[SerializeField]
	protected List<TStateInfo> _states; //Field offset: 0x0

	public TStateInfo Current
	{
		 get { } //Length: 81
	}

	public virtual int MaxState
	{
		 get { } //Length: 41
	}

	public virtual string StateName
	{
		 get { } //Length: 124
	}

	public List<TStateInfo> States
	{
		 get { } //Length: 5
	}

	protected StateElementBase`1() { }

	public TStateInfo get_Current() { }

	public virtual int get_MaxState() { }

	public virtual string get_StateName() { }

	public List<TStateInfo> get_States() { }

	[CanBeNull]
	public TStateInfo GetState(string stateName) { }

	public override int GetStateIndex(string stateName) { }

	public virtual bool IsStatesExists() { }

	protected override void OnDestroy() { }

	public virtual void SetState(string stateName) { }

}

