namespace Game.Battle.Ui.Aim.Sights;

public class AimSightsUiView : MonoBehaviour
{
	private const int ActiveState = 0; //Field offset: 0x0
	private const int DisabledState = 1; //Field offset: 0x0
	[SerializeField]
	private StateGroup _sightTypeState; //Field offset: 0x20
	[SerializeField]
	private StateGroup _activeState; //Field offset: 0x28
	private bool _isVisibleByOptic; //Field offset: 0x30
	private bool _isVisibleByFullscreen; //Field offset: 0x31

	public AimSightsUiView() { }

	public void SetSightType(SightsType sightsType) { }

	public void SetVisibleByFullscreen(bool isVisible) { }

	public void SetVisibleByOptic(bool isVisible) { }

	private void UpdateVisible() { }

}

