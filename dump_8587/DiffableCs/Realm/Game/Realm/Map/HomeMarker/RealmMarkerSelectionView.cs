namespace Game.Realm.Map.HomeMarker;

public class RealmMarkerSelectionView : MonoBehaviour
{
	internal enum IconState : int
	{
		None = 0,
		Hover = 1,
		Selected = 2,
	}

	[SerializeField]
	private EnumStateElement<IconState> _selectionState; //Field offset: 0x20
	private bool _isSelected; //Field offset: 0x28

	public RealmMarkerSelectionView() { }

	public void SetSelectionState(IconState state) { }

}

