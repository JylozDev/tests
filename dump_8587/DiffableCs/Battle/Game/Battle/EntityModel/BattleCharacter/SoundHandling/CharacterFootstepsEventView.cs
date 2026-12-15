namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling;

[RequireComponent(typeof(Animator))]
public class CharacterFootstepsEventView : MonoBehaviour
{
	private const int LayerOffset = 100; //Field offset: 0x0
	private const int MoveModeOffset = 10; //Field offset: 0x0
	private const int ExtraordinaryIndex = 1000; //Field offset: 0x0
	private static readonly Vector2 _crouchMode; //Field offset: 0x0
	private static readonly Vector2 _walkMode; //Field offset: 0x8
	private static readonly Vector2 _jogMode; //Field offset: 0x10
	private static readonly Vector2[] _modes; //Field offset: 0x18
	private static readonly Vector2 _f; //Field offset: 0x20
	private static readonly Vector2 _fr; //Field offset: 0x28
	private static readonly Vector2 _r; //Field offset: 0x30
	private static readonly Vector2 _br; //Field offset: 0x38
	private static readonly Vector2 _b; //Field offset: 0x40
	private static readonly Vector2 _bl; //Field offset: 0x48
	private static readonly Vector2 _l; //Field offset: 0x50
	private static readonly Vector2 _fl; //Field offset: 0x58
	private static readonly Vector2[] _directions; //Field offset: 0x60
	private static readonly Vector2[] _knockedDirections; //Field offset: 0x68
	private int _mostWeightedMovementIndex; //Field offset: 0x20
	private int _movementSetIndex; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundGameObject>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <FootstepEvent>k__BackingField; //Field offset: 0x30
	private Animator _animator; //Field offset: 0x38

	public private Event FootstepEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SoundGameObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static CharacterFootstepsEventView() { }

	public CharacterFootstepsEventView() { }

	private void Awake() { }

	private int CalculateCurrentIndex() { }

	private void Footstep(int index) { }

	[CompilerGenerated]
	public Event get_FootstepEvent() { }

	[CompilerGenerated]
	public GameObject get_SoundGameObject() { }

	private int ResolveClosest(Vector2 blendValue, Vector2[] points) { }

	[CompilerGenerated]
	private void set_FootstepEvent(Event value) { }

	[CompilerGenerated]
	private void set_SoundGameObject(GameObject value) { }

	public void SetMovementSet(int movementSetIndex) { }

	private void Update() { }

}

