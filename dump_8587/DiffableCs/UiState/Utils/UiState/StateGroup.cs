namespace Utils.UiState;

[ExecuteInEditMode]
public class StateGroup : StateElementBase<StateInfo>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<StateInfo, String> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <Awake>b__3_0(StateInfo x) { }

	}

	[SerializeField]
	private List<StateElementBase> _elements; //Field offset: 0x30
	private bool _needSkipAwake; //Field offset: 0x38
	private bool _wasApplied; //Field offset: 0x39

	public List<StateElementBase> Elements
	{
		 get { } //Length: 5
	}

	public virtual int State
	{
		 get { } //Length: 4
		 set { } //Length: 222
	}

	public virtual string StateName
	{
		 get { } //Length: 126
	}

	public StateGroup() { }

	public virtual void ApplyStateToTarget(int index) { }

	public virtual void ApplyStateToTarget(string stateName) { }

	private void Awake() { }

	public List<StateElementBase> get_Elements() { }

	public virtual int get_State() { }

	public virtual string get_StateName() { }

	private StateElementBase GetElement(int i) { }

	public virtual int GetStateIndex(string stateName) { }

	public virtual bool IsStatesExists() { }

	[Obsolete("fix in TPSO-56783")]
	protected virtual void OnDestroy() { }

	public virtual void set_State(int value) { }

	private void SetElementsState(string stateName) { }

	public virtual void SetState(string stateName) { }

	public virtual void TakeTargetToState(int index) { }

	public virtual void TakeTargetToState(string stateName) { }

}

