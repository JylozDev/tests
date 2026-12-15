namespace UI;

public class ShortenedProxyTextSetter : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _messageLabel; //Field offset: 0x20
	[SerializeField]
	private RectTransform _containerReference; //Field offset: 0x28
	[SerializeField]
	private int _singleLineHeight; //Field offset: 0x30
	[SerializeField]
	private int _fitInLinesCount; //Field offset: 0x34
	[SerializeField]
	private bool _shorten; //Field offset: 0x38
	private string _originalText; //Field offset: 0x40

	public ShortenedProxyTextSetter() { }

	private string Fit(string text, out float estimatedHeight) { }

	private bool Fits(string s, out float h) { }

	private void OnRectTransformDimensionsChange() { }

	public void SetText(string text) { }

}

