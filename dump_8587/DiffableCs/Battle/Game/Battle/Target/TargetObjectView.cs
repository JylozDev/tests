namespace Game.Battle.Target;

public class TargetObjectView : MonoBehaviour
{
	internal enum SubsystemType : int
	{
		Raycast = 0,
		Spherecast = 1,
		InteractArea = 2,
	}

	[SerializeField]
	private SubsystemType _type; //Field offset: 0x20
	[SerializeField]
	private Transform _hintTransform; //Field offset: 0x28
	[SerializeField]
	private Transform[] _additionalHintTransforms; //Field offset: 0x30
	[SerializeField]
	private Transform _pingMarkerPositionTransform; //Field offset: 0x38
	[SerializeField]
	private Collider[] _colliders; //Field offset: 0x40
	[SerializeField]
	private UnityRaycastTargetObjectOptions _unityRaycastTargetObjectOptions; //Field offset: 0x48
	[SerializeField]
	private UnitySpherecastTargetObjectOptions _unitySpherecastTargetObjectOptions; //Field offset: 0x50
	[SerializeField]
	private InteractAreasTargetObjectOptions _interactAreasTargetObjectOptions; //Field offset: 0x58
	private TargetHintObject _targetHintObject; //Field offset: 0x60
	private Transform[] _hintTransforms; //Field offset: 0x68

	private Transform[] HintTransforms
	{
		private get { } //Length: 63
	}

	public TargetHintObject TargetHintObject
	{
		 get { } //Length: 311
	}

	public TargetObjectView() { }

	private Transform[] BuildHintTransforms() { }

	public void ClearColliders() { }

	public void ClearHintPosition() { }

	public InteractAreasTargetObject CreateInteractAreas(IReadOnlyList<OBB> localObbs, IPositionModel positionModel, IRotationModel rotationModel) { }

	public InteractAreasTargetObject CreateInteractAreas(int entityId, IReadOnlyList<OBB> localObbs, IPositionModel positionModel, IRotationModel rotationModel) { }

	public ITargetObject CreateTargetObject(int entityId) { }

	public ITargetObject CreateTargetObject() { }

	private Transform[] get_HintTransforms() { }

	public TargetHintObject get_TargetHintObject() { }

	public void Initialize(SubsystemType type, UnityRaycastTargetObjectOptions unityRaycastTargetObjectOptions, UnitySpherecastTargetObjectOptions unitySpherecastTargetObjectOptions, InteractAreasTargetObjectOptions interactAreasTargetObjectOptions, Collider[] colliders, Transform hintTransform, Transform pingMarkerPositionTransform, Transform[] additionalHintTransforms) { }

	public void SetColliders(Collider[] colliders) { }

	public void SetExternalOptions(UnityRaycastTargetOptions[] options) { }

	public void SetHintPosition(Transform hintPosition) { }

	public void SetHintPositionsFromTargetObject(TargetObjectView source) { }

}

