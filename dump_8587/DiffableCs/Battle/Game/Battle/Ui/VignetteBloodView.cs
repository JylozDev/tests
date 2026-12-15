namespace Game.Battle.Ui;

public class VignetteBloodView : MonoBehaviour
{
	[SerializeField]
	private BloodParam[] bloodParam; //Field offset: 0x20
	[SerializeField]
	private Image blood1; //Field offset: 0x28
	[SerializeField]
	private Image blood2; //Field offset: 0x30
	private int _bloodIndex; //Field offset: 0x38

	public VignetteBloodView() { }

	private void Awake() { }

	public void SetHp(float hp) { }

	public void SetInstantAnim() { }

	public void Update() { }

}

