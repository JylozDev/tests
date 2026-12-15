namespace Game.Battle.Target;

public class InteractAreasTargetSubsystem : TargetSubsystem<InteractAreasTargetObject>
{
	[IsReadOnly]
	internal struct Options
	{
		private readonly float _requiredDot; //Field offset: 0x0
		private readonly IPositionModel _positionModel; //Field offset: 0x8
		[CompilerGenerated]
		private readonly InteractAreasConditionType <Condition>k__BackingField; //Field offset: 0x10

		public InteractAreasConditionType Condition
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public Vector3 Position
		{
			 get { } //Length: 49
		}

		public float RequiredDot
		{
			 get { } //Length: 523
		}

		public Options(InteractAngle interactAngle, InteractAreasConditionType condition, IPositionModel positionModel) { }

		public bool CheckFitsInSector(float dotProduct) { }

		[CompilerGenerated]
		public InteractAreasConditionType get_Condition() { }

		public Vector3 get_Position() { }

		public float get_RequiredDot() { }

	}

	private readonly Dictionary<InteractAreasTargetObject, IDisposableUpdater> _regularGridUpdaters; //Field offset: 0x38
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly Dictionary<Int32, KinematicObjectsControllerModel> _kinematicObjectsControllers; //Field offset: 0x48
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x50
	private readonly Dictionary<Int32, IInteractEntityModel> _interactEntities; //Field offset: 0x58
	private readonly InteractAreasNearPlayerModel _nearInteractAreas; //Field offset: 0x60
	private readonly Dictionary<InteractAreasTargetObject, Int32> _gridIdByTargetObject; //Field offset: 0x68
	private readonly Dictionary<Int32, VehicleModel> _vehicles; //Field offset: 0x70

	public InteractAreasTargetSubsystem(BattleModel battleModel, WorldEntitiesModel worldEntitiesModel, InteractRaycastModel interactRaycastModel) { }

	private bool CheckAngle(in Options options, out float dot) { }

	private bool CheckConditions(BattleCharacterModel player, int entityId, in Options options) { }

	private bool CheckInteractAreaByInteractEntities(IInteractEntityModel interactEntityModel, BattleCharacterModel model, int entityId, ref InteractAreaHitResult debugResult) { }

	private bool CheckInteractAreaByKinematicRaycast(BattleCharacterModel model, Vector3 position, int entityId, ref InteractAreaHitResult debugResult) { }

	protected virtual void OnAdd(InteractAreasTargetObject targetObject) { }

	protected virtual void OnAddProvider(ITargetProvider targetProvider, string debugId) { }

	protected virtual void OnRemove(InteractAreasTargetObject targetObject) { }

	protected virtual void OnRemoveProvider(ITargetProvider targetProvider) { }

	protected virtual bool TryFindTarget(out ITargetObject targetObject, out ITargetProvider targetProvider, out float distance) { }

}

