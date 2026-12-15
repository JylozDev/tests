namespace Game.Battle.Entities.Player.BattleAssistance;

public class BattleAssistanceTargetView : MonoBehaviour, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[Header("General")]
	[SerializeField]
	private Collider <Collider>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <CenterPoint>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Targeting")]
	[SerializeField]
	private Transform <MainTargetPoint>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private List<AdditionalTargetPoint> <AdditionalTargetPoints>k__BackingField; //Field offset: 0x38
	[Header("Aim Assist")]
	[SerializeField]
	private Vector2 _aimAssistWorldRectSize; //Field offset: 0x40
	[Header("Auto Fire")]
	[SerializeField]
	private Vector2 _autoFireWorldRectSize; //Field offset: 0x48
	[CompilerGenerated]
	private Vector2 <AimAssistWorldRectHalfSize>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Vector2 <AutoFireWorldRectHalfSize>k__BackingField; //Field offset: 0x58

	public private List<AdditionalTargetPoint> AdditionalTargetPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 AimAssistWorldRectHalfSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Vector2 AutoFireWorldRectHalfSize
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Transform CenterPoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Collider Collider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MainTargetPoint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattleAssistanceTargetView() { }

	[CompilerGenerated]
	public List<AdditionalTargetPoint> get_AdditionalTargetPoints() { }

	[CompilerGenerated]
	public Vector2 get_AimAssistWorldRectHalfSize() { }

	[CompilerGenerated]
	public Vector2 get_AutoFireWorldRectHalfSize() { }

	[CompilerGenerated]
	public Transform get_CenterPoint() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	[CompilerGenerated]
	public Transform get_MainTargetPoint() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void OnDrawGizmosSelected() { }

	[CompilerGenerated]
	private void set_AdditionalTargetPoints(List<AdditionalTargetPoint> value) { }

	[CompilerGenerated]
	private void set_AimAssistWorldRectHalfSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_AutoFireWorldRectHalfSize(Vector2 value) { }

	[CompilerGenerated]
	private void set_CenterPoint(Transform value) { }

	[CompilerGenerated]
	private void set_Collider(Collider value) { }

	[CompilerGenerated]
	private void set_MainTargetPoint(Transform value) { }

}

