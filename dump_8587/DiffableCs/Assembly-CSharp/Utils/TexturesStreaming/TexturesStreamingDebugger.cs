namespace Utils.TexturesStreaming;

public class TexturesStreamingDebugger : MonoBehaviour
{
	private const double _bytesPerMebibyte = 1048576; //Field offset: 0x0
	private const float _refreshInterval = 0,25; //Field offset: 0x0
	[SerializeField]
	private TextMeshProUGUI _texturesInfo; //Field offset: 0x20
	private readonly StringBuilder _stringBuilder; //Field offset: 0x28
	private float _nextRefreshTime; //Field offset: 0x30

	public TexturesStreamingDebugger() { }

	private void AppendMemory(string label, ulong bytes) { }

	private void Awake() { }

	private void Update() { }

}

