namespace Game.Global.UI.Tooltip;

public class CharacteristicBarView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _bar; //Field offset: 0x20
	[SerializeField]
	private bool _rightToLeft; //Field offset: 0x28

	public CharacteristicBarView() { }

	public void SetValue(float value) { }

}

