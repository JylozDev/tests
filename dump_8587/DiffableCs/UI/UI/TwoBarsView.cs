namespace UI;

public class TwoBarsView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _rect1; //Field offset: 0x20
	[SerializeField]
	private RectTransform _rect2; //Field offset: 0x28
	[SerializeField]
	private bool _updateEachFrame; //Field offset: 0x30
	private Image _imageFirst; //Field offset: 0x38
	private Image _imageSecond; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"from", "to"})]
	private ValueTuple<Single, Single> _first; //Field offset: 0x48
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"from", "to"})]
	private ValueTuple<Single, Single> _second; //Field offset: 0x50
	private bool _inited; //Field offset: 0x58

	public TwoBarsView() { }

	private void OnEnable() { }

	public void SetColor(Color color, bool isFirst) { }

	public void SetProgress(float from, float to, bool isFirst) { }

	private void SetValues(RectTransform rect, ValueTuple<Single, Single> pos) { }

	private void Update() { }

}

