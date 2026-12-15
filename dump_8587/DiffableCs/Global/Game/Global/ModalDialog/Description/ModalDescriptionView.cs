namespace Game.Global.ModalDialog.Description;

public class ModalDescriptionView : MonoBehaviour, IComponentContent
{
	[SerializeField]
	private LocalizeStringEvent _localizeStringEvent; //Field offset: 0x20
	[SerializeField]
	private TextMeshProUGUI _text; //Field offset: 0x28

	public ModalDescriptionView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	public void SetAlignment(ModalAlignment modalAlignment) { }

	public void SetText(IText text) { }

}

