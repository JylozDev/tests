namespace Utils.UiState;

[DisallowMultipleComponent]
public class GameObjectMultiple : MonoBehaviour
{
	private readonly HashSet<StateGameObjectMultiple> _summary; //Field offset: 0x20

	public GameObjectMultiple() { }

	public void Add(StateGameObjectMultiple state) { }

	public void Remove(StateGameObjectMultiple state) { }

	private void UpdateState() { }

}

