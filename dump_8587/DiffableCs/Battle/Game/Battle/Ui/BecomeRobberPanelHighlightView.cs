namespace Game.Battle.Ui;

public class BecomeRobberPanelHighlightView : MonoBehaviour
{
	private const int _active = 0; //Field offset: 0x0
	private const int _inactive = 1; //Field offset: 0x0
	[SerializeField]
	private TweenAnimation _highlightAimation; //Field offset: 0x20
	[SerializeField]
	private StateGroup _interactableState; //Field offset: 0x28

	public BecomeRobberPanelHighlightView() { }

	private void OnDisable() { }

	public void PlayHighlight() { }

	public void ResetHighlight() { }

	public void SetInteractable(bool value) { }

}

