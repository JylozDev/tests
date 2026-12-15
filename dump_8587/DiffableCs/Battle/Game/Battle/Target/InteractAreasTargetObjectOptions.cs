namespace Game.Battle.Target;

public class InteractAreasTargetObjectOptions
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public Transform targetObjectView; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal OBB <BuildGlobal>b__0(OBBBox box) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Transform targetObjectView; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal OBB <BuildGlobal>b__0(OBBBox box) { }

	}

	[HideInInspector]
	[SerializeField]
	public int EntityId; //Field offset: 0x10
	[SerializeField]
	public LocalizedString TargetName; //Field offset: 0x18
	[SerializeField]
	protected OBBBox[] _obbScope; //Field offset: 0x20
	[SerializeField]
	private Transform _interactPosition; //Field offset: 0x28
	[SerializeField]
	private InteractAngle _interactAngle; //Field offset: 0x30
	[SerializeField]
	private InteractAreasConditionType _areasCondition; //Field offset: 0x38

	public InteractAreasTargetObjectOptions(int entityId, LocalizedString targetName, OBBBox[] obbScope, Transform interactPosition, InteractAngle interactAngle, InteractAreasConditionType areasCondition) { }

	public InteractAreasTargetObject BuildGlobal(int entityId, TargetHintObject targetHintObject, Transform targetObjectView) { }

	public InteractAreasTargetObject BuildGlobal(TargetHintObject targetHintObject, Transform targetObjectView) { }

	public InteractAreasTargetObject BuildLocal(int entityId, IReadOnlyList<OBB> localObbs, TargetHintObject targetHintObject, IPositionModel positionModel, IRotationModel rotationModel) { }

	public InteractAreasTargetObject BuildLocal(IReadOnlyList<OBB> localObbs, TargetHintObject targetHintObject, IPositionModel positionModel, IRotationModel rotationModel) { }

	protected Options GetOptions(IPositionModel positionModel) { }

}

