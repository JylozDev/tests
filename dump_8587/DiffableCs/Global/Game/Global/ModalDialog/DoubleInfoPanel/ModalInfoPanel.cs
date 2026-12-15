namespace Game.Global.ModalDialog.DoubleInfoPanel;

public class ModalInfoPanel
{
	[SerializeField]
	private LocalizeStringEvent _header; //Field offset: 0x10
	[SerializeField]
	private LocalizeStringEvent _text; //Field offset: 0x18
	[SerializeField]
	private GameObject _warningPanel; //Field offset: 0x20

	public ModalInfoPanel() { }

	public void Clear() { }

	public void Set(bool isWarningPanelActive, LocalizedString header, IText text) { }

}

