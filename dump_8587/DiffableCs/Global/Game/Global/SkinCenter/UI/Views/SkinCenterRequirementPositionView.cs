namespace Game.Global.SkinCenter.UI.Views;

public class SkinCenterRequirementPositionView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _requirement; //Field offset: 0x20
	[SerializeField]
	private RectTransform _content; //Field offset: 0x28
	[SerializeField]
	private RectTransform _scroll; //Field offset: 0x30
	private readonly Vector3[] _worldCorners; //Field offset: 0x38

	public SkinCenterRequirementPositionView() { }

	private void LateUpdate() { }

}

