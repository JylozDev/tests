namespace Utils.UiState;

public class StateCanvasGroupInfo : StateInfo<CanvasGroup>
{
	[SerializeField]
	private float _alpha; //Field offset: 0x18
	[SerializeField]
	private bool _interactable; //Field offset: 0x1C
	[SerializeField]
	private bool _blocksRaycasts; //Field offset: 0x1D
	[SerializeField]
	private bool _ignoreParentGroups; //Field offset: 0x1E

	public StateCanvasGroupInfo() { }

	public virtual void Apply(CanvasGroup target) { }

	public virtual void Take(CanvasGroup target) { }

}

