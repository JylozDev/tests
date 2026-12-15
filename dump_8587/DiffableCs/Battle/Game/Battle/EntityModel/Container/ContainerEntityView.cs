namespace Game.Battle.EntityModel.Container;

public class ContainerEntityView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ContainerAnimationView <AnimationView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <DrillParent>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private Vector3 _overlayPosition; //Field offset: 0x30

	public private ContainerAnimationView AnimationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform DrillParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Vector3 OverlayPosition
	{
		 get { } //Length: 103
	}

	public ContainerEntityView() { }

	[CompilerGenerated]
	public ContainerAnimationView get_AnimationView() { }

	[CompilerGenerated]
	public Transform get_DrillParent() { }

	public Vector3 get_OverlayPosition() { }

	[CompilerGenerated]
	private void set_AnimationView(ContainerAnimationView value) { }

	[CompilerGenerated]
	private void set_DrillParent(Transform value) { }

}

