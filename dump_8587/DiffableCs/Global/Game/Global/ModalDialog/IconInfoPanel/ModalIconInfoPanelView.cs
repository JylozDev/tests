namespace Game.Global.ModalDialog.IconInfoPanel;

public class ModalIconInfoPanelView : MonoBehaviour, IComponentContent
{
	[SerializeField]
	private Image _icon; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _nameLabel; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _valueLabel; //Field offset: 0x30

	public ModalIconInfoPanelView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	public void Set(Sprite icon, IText nameLabel, IText valueLabel) { }

}

