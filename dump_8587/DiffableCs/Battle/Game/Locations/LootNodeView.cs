namespace Game.Locations;

public class LootNodeView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private StateElementBase <FullnessState>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ContainerAnimationView <AnimationView>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private LightedView _lightedView; //Field offset: 0x38

	public private ContainerAnimationView AnimationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateElementBase FullnessState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LootNodeView() { }

	[CompilerGenerated]
	public ContainerAnimationView get_AnimationView() { }

	[CompilerGenerated]
	public StateElementBase get_FullnessState() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_AnimationView(ContainerAnimationView value) { }

	[CompilerGenerated]
	private void set_FullnessState(StateElementBase value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

	public void SetState(LootNodeState state) { }

	public bool TryGetLightedView(out LightedView view) { }

}

