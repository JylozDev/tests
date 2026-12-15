namespace Game.Battle.Ui;

public class KeyboardMouseCarSirenButtonView : MonoBehaviour, ISirenView
{
	private const int _activeState = 1; //Field offset: 0x0
	private const int _inactiveState = 0; //Field offset: 0x0
	[SerializeField]
	private StateGroup _active; //Field offset: 0x20

	public KeyboardMouseCarSirenButtonView() { }

	public override void SetSiren(bool isOn) { }

}

