namespace UI;

public class BarView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _rect1; //Field offset: 0x20
	private Image _image; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"from", "to"})]
	private ValueTuple<Single, Single> _first; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"from", "to"})]
	private ValueTuple<Single, Single> _second; //Field offset: 0x38
	private bool _inited; //Field offset: 0x40

	public BarView() { }

	private void OnEnable() { }

	public void Set(float from, float to) { }

	private void SetValues(RectTransform rect, ValueTuple<Single, Single> pos) { }

	private void Update() { }

}

