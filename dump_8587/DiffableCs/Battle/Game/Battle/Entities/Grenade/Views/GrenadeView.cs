namespace Game.Battle.Entities.Grenade.Views;

public class GrenadeView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private HidingObjectView <HidingObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private SphereCollider <SmokescreenCollider>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private RendersVisibleView <RenderersVisibleView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private ParticleSystem <Trail>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private AkRoomAwareObject <RoomVisitor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private Transform _transform; //Field offset: 0x50

	public private HidingObjectView HidingObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RendersVisibleView RenderersVisibleView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AkRoomAwareObject RoomVisitor
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SphereCollider SmokescreenCollider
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

	public private ParticleSystem Trail
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public GrenadeView() { }

	[CompilerGenerated]
	public HidingObjectView get_HidingObjectView() { }

	[CompilerGenerated]
	public RendersVisibleView get_RenderersVisibleView() { }

	[CompilerGenerated]
	public AkRoomAwareObject get_RoomVisitor() { }

	[CompilerGenerated]
	public SphereCollider get_SmokescreenCollider() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	[CompilerGenerated]
	public ParticleSystem get_Trail() { }

	public override void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_HidingObjectView(HidingObjectView value) { }

	[CompilerGenerated]
	private void set_RenderersVisibleView(RendersVisibleView value) { }

	[CompilerGenerated]
	private void set_RoomVisitor(AkRoomAwareObject value) { }

	[CompilerGenerated]
	private void set_SmokescreenCollider(SphereCollider value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_Trail(ParticleSystem value) { }

	public void SetPositionAndRotation(Vector3 position, Quaternion orientation) { }

}

