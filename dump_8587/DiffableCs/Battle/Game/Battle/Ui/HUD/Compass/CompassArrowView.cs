namespace Game.Battle.Ui.HUD.Compass;

public class CompassArrowView : MonoBehaviour
{
	[SerializeField]
	private GameObject _firstArrow; //Field offset: 0x20
	[SerializeField]
	private GameObject _secondArrow; //Field offset: 0x28
	private int _count; //Field offset: 0x30

	public CompassArrowView() { }

	public void SetCount(int count) { }

}

