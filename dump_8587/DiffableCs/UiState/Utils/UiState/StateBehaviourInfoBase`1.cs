namespace Utils.UiState;

public abstract class StateBehaviourInfoBase : StateInfo<TBehaviour>
{
	[SerializeField]
	private bool _enable; //Field offset: 0x0

	public bool Enable
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	protected StateBehaviourInfoBase`1() { }

	public virtual void Apply(TBehaviour target) { }

	public bool get_Enable() { }

	public void set_Enable(bool value) { }

	public virtual void Take(TBehaviour target) { }

}

