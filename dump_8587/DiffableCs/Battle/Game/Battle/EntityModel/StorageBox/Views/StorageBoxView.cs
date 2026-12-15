namespace Game.Battle.EntityModel.StorageBox.Views;

public class StorageBoxView : MonoBehaviour, IRoomCulledView
{
	[CompilerGenerated]
	[SerializeField]
	private Collider <Collider>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerParent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x30
	[SerializeField]
	public TweenGroup _animation; //Field offset: 0x38
	private bool _isStorageBoxOpened; //Field offset: 0x40

	public private Collider Collider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform MarkerParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StorageBoxView() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	[CompilerGenerated]
	public Transform get_MarkerParent() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_Collider(Collider value) { }

	[CompilerGenerated]
	private void set_MarkerParent(Transform value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public void SetAnimationProgress(bool isStorageBoxOpened, int progress) { }

	public void SetOpened(bool isStorageBoxOpened) { }

	public override void SetRoomCulled(bool value) { }

}

