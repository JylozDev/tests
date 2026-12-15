namespace Utils.UiState;

public class StateRectTransformInfo : StateInfo<RectTransform>
{
	[SerializeField]
	private Vector2 _anchorMin; //Field offset: 0x18
	[SerializeField]
	private Vector2 _anchorMax; //Field offset: 0x20
	[SerializeField]
	private Vector2 _anchoredPosition; //Field offset: 0x28
	[SerializeField]
	private Vector2 _sizeDelta; //Field offset: 0x30
	[SerializeField]
	private Vector2 _pivot; //Field offset: 0x38
	[SerializeField]
	private Quaternion _localRotation; //Field offset: 0x40
	[SerializeField]
	private Vector3 _localVector3Rotation; //Field offset: 0x50
	[SerializeField]
	private Vector3 _localScale; //Field offset: 0x5C
	[SerializeField]
	private bool _useVectorRotation; //Field offset: 0x68

	public StateRectTransformInfo() { }

	public virtual void Apply(RectTransform target) { }

	public virtual void Take(RectTransform target) { }

}

