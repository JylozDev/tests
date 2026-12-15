namespace Utils.UiState;

public abstract class StateInfo : StateInfo
{

	protected StateInfo`1() { }

	public abstract void Apply(T target) { }

	public abstract void Take(T target) { }

}

