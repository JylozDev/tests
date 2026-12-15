namespace UI;

[ExecuteInEditMode]
[RequireComponent(typeof(TMP_Text))]
public class ShearedText : MonoBehaviour
{
	[Range(-30, 30)]
	[SerializeField]
	private float _perLineOffset; //Field offset: 0x20
	private TMP_Text _cachedLabel; //Field offset: 0x28
	private TMP_MeshInfo[] _copy; //Field offset: 0x30
	private bool _isInited; //Field offset: 0x38

	public ShearedText() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnValidate() { }

	private void ShearText(TMP_TextInfo textInfo) { }

	private void Update() { }

}

