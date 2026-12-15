namespace Game.Battle.Ui;

public class ProlongedActionView : MonoBehaviour
{
	[SerializeField]
	private LocalizeStringEvent _label; //Field offset: 0x20
	[SerializeField]
	private RectTransform _progress; //Field offset: 0x28

	public ProlongedActionView() { }

	public void SetLabel(LocalizedString label) { }

	public void SetProgress(float value) { }

}

