namespace Game.Battle.Entities.Building.Views;

public class LootObjectView : MonoBehaviour, IRoomCulledView
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Collider <Collider>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <IsVisibleOutOfReplication>k__BackingField; //Field offset: 0x30
	private bool _isTaken; //Field offset: 0x31
	private bool _isRoomCulled; //Field offset: 0x32

	public private Collider Collider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsVisibleOutOfReplication
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LootObjectView() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	[CompilerGenerated]
	public bool get_IsVisibleOutOfReplication() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_Collider(Collider value) { }

	[CompilerGenerated]
	private void set_IsVisibleOutOfReplication(bool value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public void SetPosition(Vector3 position) { }

	public override void SetRoomCulled(bool value) { }

	public void SetRotation(Quaternion rotation) { }

	public void SetTaken(bool value) { }

	private void UpdateActive() { }

}

