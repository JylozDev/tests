namespace Utils.Animations;

public class PlayAnimationWithRandomStart : MonoBehaviour
{
	[SerializeField]
	private Animation _animation; //Field offset: 0x20
	[SerializeField]
	private bool _useRandomStartTime; //Field offset: 0x28
	[Header("0 - Start animation, 1 - End animation (If UseRandomStartTime Off)")]
	[Range(0, 1)]
	[SerializeField]
	private float _startTime; //Field offset: 0x2C

	public PlayAnimationWithRandomStart() { }

	private void OnEnable() { }

}

