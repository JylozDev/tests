namespace Utils.UiState;

public class StateGameObjectMultipleInfo : StateInfo<GameObjectMultiple>
{
	[SerializeField]
	private bool _isActive; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	private StateGameObjectMultiple _state; //Field offset: 0x20

	public StateGameObjectMultipleInfo() { }

	public virtual void Apply(GameObjectMultiple target) { }

	public virtual void Take(GameObjectMultiple target) { }

}

