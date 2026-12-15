namespace Game.Battle.EntityModel.Player.Shoot;

public class DamagePopupView : MonoBehaviour
{
	[SerializeField]
	private TweenAnimation _tweenAnimation; //Field offset: 0x20
	[SerializeField]
	private RectTransform _textCnt; //Field offset: 0x28
	[SerializeField]
	private float _badFactor; //Field offset: 0x30
	[SerializeField]
	private float _xAnimFactorMin; //Field offset: 0x34
	[SerializeField]
	private float _xAnimFactorMax; //Field offset: 0x38
	[SerializeField]
	private float _yAnimFactorMin; //Field offset: 0x3C
	[SerializeField]
	private float _yAnimFactorMax; //Field offset: 0x40
	[SerializeField]
	private TextMeshProUGUI _textLabel; //Field offset: 0x48
	[SerializeField]
	private float _headScaleModificator; //Field offset: 0x50
	[SerializeField]
	private PaletteColor _headColor; //Field offset: 0x58
	[SerializeField]
	private PaletteColor _armorColor; //Field offset: 0x60
	[SerializeField]
	private PaletteColor _immuneColor; //Field offset: 0x68
	private RectTransform _rectTransform; //Field offset: 0x70
	private bool _isVisible; //Field offset: 0x78
	private Color _regular; //Field offset: 0x7C
	private Vector3 _regularScale; //Field offset: 0x8C
	private Vector3 _headScale; //Field offset: 0x98

	public float BadFactor
	{
		 get { } //Length: 6
	}

	public float Duration
	{
		 get { } //Length: 38
	}

	public DamagePopupView() { }

	private void Awake() { }

	public float get_BadFactor() { }

	public float get_Duration() { }

	public void Reset() { }

	public void SetAnimPosition(float animProgress, bool isRight, float dataAnimRndX, float dataAnimRndY) { }

	public void SetPosition(Vector2 position) { }

	public void SetVisible(bool flag) { }

	public void Show(int damage, bool isHead, bool isArmor) { }

	public void ShowImmune(string text) { }

}

