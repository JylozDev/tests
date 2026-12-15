namespace Game.Battle.Entities.Plot.PlotContainers.Views;

public class PlotContainerView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<PlotContainerContextDescription> <Identified>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Collider <Collider>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TweenGroup <Animation>k__BackingField; //Field offset: 0x40
	private bool _isBreach; //Field offset: 0x48

	public TweenGroup Animation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Collider Collider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private IdentifiedProperty<PlotContainerContextDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PlotContainerView() { }

	[CompilerGenerated]
	public TweenGroup get_Animation() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	[CompilerGenerated]
	public IdentifiedProperty<PlotContainerContextDescription> get_Identified() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	public void set_Animation(TweenGroup value) { }

	[CompilerGenerated]
	public void set_Collider(Collider value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<PlotContainerContextDescription> value) { }

	[CompilerGenerated]
	public void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

	public void SetAnimationProgress(bool isOpened, float progress) { }

	public void SetOpened(bool isOpened) { }

}

