namespace Game.Battle.EntityModel.BattleCharacter.Location;

public class HidingInteractionView : MonoBehaviour, IComponentContent
{
	private readonly HashSet<ValueTuple`2<Collider, HidingObjectView>> _colliders; //Field offset: 0x20
	private int _crouchOnlyCount; //Field offset: 0x28
	private int _outsideVisionCount; //Field offset: 0x2C
	private int _spatialStructId; //Field offset: 0x30

	public bool HasOutsideVision
	{
		 get { } //Length: 66
	}

	public HidingInteractionView() { }

	private void Awake() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	public bool get_HasOutsideVision() { }

	public bool IsHidden(bool isCrouching) { }

	private void OnDestroy() { }

	private void OnTriggerEnterCallback(int _, Collider collision) { }

	private void OnTriggerExitCallback(int _, Collider collision) { }

	private void Update() { }

}

