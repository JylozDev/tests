namespace Game.Battle.Target;

public abstract class UnityTargetObjectOptions
{
	internal enum OptionsType : int
	{
		ByDistance = 0,
		ByEntity = 1,
		ByEntityHit = 2,
	}

	[SerializeField]
	public int EntityId; //Field offset: 0x10
	[SerializeField]
	public LocalizedString TargetName; //Field offset: 0x18
	[SerializeField]
	public Transform InteractPosition; //Field offset: 0x20
	[SerializeField]
	protected OptionsType _optionsType; //Field offset: 0x28
	[SerializeField]
	public RaycastTargetOptions RaycastTargetOptions; //Field offset: 0x2C
	[SerializeField]
	protected Collider[] _colliders; //Field offset: 0x40
	[SerializeField]
	private float _distance; //Field offset: 0x48
	private UnityRaycastTargetOptions[] _options; //Field offset: 0x50

	protected UnityTargetObjectOptions(int entityId, LocalizedString targetName, Transform interactPosition, OptionsType optionsType, RaycastTargetOptions raycastTargetOptions, Collider[] colliders, float distance) { }

	public abstract ITargetObject Build(int entityId, TargetHintObject targetHintObject) { }

	public abstract ITargetObject Build(TargetHintObject targetHintObject) { }

	protected UnityRaycastTargetOptions GetOptions() { }

	protected UnityRaycastTargetOptions GetOptions(int entityId) { }

	public void SetColliders(Collider[] colliders) { }

	public void SetExternalOptions(UnityRaycastTargetOptions[] options) { }

}

