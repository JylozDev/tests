namespace Game;

[ExecuteAlways]
[RequireComponent(typeof(CanvasScaler))]
public class CanvasScalerView : MonoBehaviour
{
	private CanvasScaler _canvasScaler; //Field offset: 0x20
	[SerializeField]
	private CanvasScalerViewDescription _scalerDescription; //Field offset: 0x28
	private int _width; //Field offset: 0x30
	private int _height; //Field offset: 0x34
	private float _match; //Field offset: 0x38

	public CanvasScalerView() { }

	private void Awake() { }

	private bool IsIpadScreen() { }

	private bool IsLongScreen() { }

	private void Update() { }

	private void UpdateMatch() { }

}

