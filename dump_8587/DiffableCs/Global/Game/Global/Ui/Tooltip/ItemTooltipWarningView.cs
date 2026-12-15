namespace Game.Global.UI.Tooltip;

public class ItemTooltipWarningView : MonoBehaviour
{
	[SerializeField]
	private GameObject _container; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _warning1; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _warning2; //Field offset: 0x30
	private GameObject _warning1GameObject; //Field offset: 0x38
	private GameObject _warning2GameObject; //Field offset: 0x40

	public ItemTooltipWarningView() { }

	public void Hide() { }

	public void SetWarnings(IText warning1, IText warning2) { }

}

