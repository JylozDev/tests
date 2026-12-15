namespace Game.Battle.Entities.Player.BattleAssistance;

public class BattleAssistanceViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	private class BattleAssistanceWeaponDescriptionNode : ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _id; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private IdentifiedProperty<WeaponDescription> <WeaponDescription>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private BattleAssistanceWeaponViewDescription <ViewDescription>k__BackingField; //Field offset: 0x20

		public private BattleAssistanceWeaponViewDescription ViewDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private IdentifiedProperty<WeaponDescription> WeaponDescription
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public BattleAssistanceWeaponDescriptionNode() { }

		[CompilerGenerated]
		public BattleAssistanceWeaponViewDescription get_ViewDescription() { }

		[CompilerGenerated]
		public IdentifiedProperty<WeaponDescription> get_WeaponDescription() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

		[CompilerGenerated]
		private void set_ViewDescription(BattleAssistanceWeaponViewDescription value) { }

		[CompilerGenerated]
		private void set_WeaponDescription(IdentifiedProperty<WeaponDescription> value) { }

	}

	internal struct RectScaleDistanceNode
	{
		public float Distance; //Field offset: 0x0
		public float Scale; //Field offset: 0x4

	}

	internal struct TargetPointDistanceNode
	{
		public TargetPointRange Range; //Field offset: 0x0
		public float Distance; //Field offset: 0x4

	}

	[CompilerGenerated]
	[SerializeField]
	private AimAssistViewDescription <AimAssistViewDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private AutoAimViewDescription <AutoAimViewDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private float <MinDistance>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private int <RegularGridCellSize>k__BackingField; //Field offset: 0x2C
	[SerializeField]
	private TargetPointDistanceNode[] _targetPointDistances; //Field offset: 0x30
	[SerializeField]
	private RectScaleDistanceNode[] _rectScaleDistances; //Field offset: 0x38
	[SerializeField]
	private BattleAssistanceWeaponDescriptionNode[] _battleAssistanceWeaponDescriptionNodes; //Field offset: 0x40
	public readonly Dictionary<TargetPointRange, Single> TargetPointDistances; //Field offset: 0x48
	public readonly Dictionary<WeaponDescription, BattleAssistanceWeaponViewDescription> BattleAssistanceWeaponViewDescriptions; //Field offset: 0x50

	public private AimAssistViewDescription AimAssistViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AutoAimViewDescription AutoAimViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float MinDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private int RegularGridCellSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public BattleAssistanceViewDescription() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__25_0() { }

	[CompilerGenerated]
	private object <GetCurrentValuesCheatsOnly>b__25_1() { }

	[CompilerGenerated]
	public AimAssistViewDescription get_AimAssistViewDescription() { }

	[CompilerGenerated]
	public AutoAimViewDescription get_AutoAimViewDescription() { }

	[CompilerGenerated]
	public float get_MinDistance() { }

	[CompilerGenerated]
	public int get_RegularGridCellSize() { }

	[Conditional("DEVELOP")]
	public void GetCurrentValuesCheatsOnly(List<Func`1<Object>> values) { }

	public float GetRectScale(float distance) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AimAssistViewDescription(AimAssistViewDescription value) { }

	[CompilerGenerated]
	private void set_AutoAimViewDescription(AutoAimViewDescription value) { }

	[CompilerGenerated]
	private void set_MinDistance(float value) { }

	[CompilerGenerated]
	private void set_RegularGridCellSize(int value) { }

	[Conditional("DEVELOP")]
	public void UpdateParametersCheatsOnly(float minDistance, int regularGridCellSize) { }

}

