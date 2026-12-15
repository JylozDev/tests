namespace Game.Battle.UniversalDialogViewMechanics.Sector.Views;

public class SectorView : MonoBehaviour
{
	[SerializeField]
	private SectorElementView[] _sectorElementViews; //Field offset: 0x20

	public SectorView() { }

	public void SetSectorIcon(int index, Sprite sprite) { }

}

