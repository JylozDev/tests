namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling;

[RequireComponent(typeof(Animator))]
public class BodyGroundedEventView : MonoBehaviour
{
	private const float _postDelay = 0,4; //Field offset: 0x0
	private float _timeToNextPost; //Field offset: 0x20
	[SerializeField]
	private AkGameObj _akGameObj; //Field offset: 0x28
	[SerializeField]
	private Event _bodyGrounded; //Field offset: 0x30
	private GameObject _soundEmitter; //Field offset: 0x38

	public BodyGroundedEventView() { }

	private void Awake() { }

	private void BodyGrounded() { }

}

