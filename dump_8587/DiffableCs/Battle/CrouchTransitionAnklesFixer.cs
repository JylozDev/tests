//Type is in global namespace

public class CrouchTransitionAnklesFixer : MonoBehaviour
{
	[SerializeField]
	private Animator _charAnimator; //Field offset: 0x20
	[SerializeField]
	private AnimationCurve _ankleInfluencer; //Field offset: 0x28
	[SerializeField]
	private float _ankleCorrection; //Field offset: 0x30
	[SerializeField]
	private Transform[] _ankles; //Field offset: 0x38

	public CrouchTransitionAnklesFixer() { }

	private void LateUpdate() { }

}

