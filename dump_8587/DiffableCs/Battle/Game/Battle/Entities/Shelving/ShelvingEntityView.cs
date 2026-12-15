namespace Game.Battle.Entities.Shelving;

public class ShelvingEntityView : MonoBehaviour, IRoomCulledView
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Collider <Collider>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform <CargoParent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private TweenGroup _animation; //Field offset: 0x48
	private bool _isOpened; //Field offset: 0x50

	public private Transform CargoParent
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

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SoundEmitter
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

	public ShelvingEntityView() { }

	[CompilerGenerated]
	public Transform get_CargoParent() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_CargoParent(Transform value) { }

	[CompilerGenerated]
	private void set_Collider(Collider value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public void SetAnimationProgress(bool isOpened, int progress) { }

	public void SetOpened(bool isOpened) { }

	public override void SetRoomCulled(bool value) { }

}

