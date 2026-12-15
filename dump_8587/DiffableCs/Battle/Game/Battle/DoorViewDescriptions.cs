namespace Game.Battle;

public class DoorViewDescriptions : ViewDescriptions<DoorDescription, DoorViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private Switch <KinematicDoorWwiseSwitch>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private AssetReference _animatedGlass; //Field offset: 0x30
	[SerializeField]
	private AssetReference _animatedGlassFrame; //Field offset: 0x38
	[CompilerGenerated]
	private PooledLoadedComponentContent<CompositeBreakableAnimationView> <AnimatedGlass>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private PooledLoadedComponentContent<CompositeBreakableAnimationView> <AnimatedGlassFrame>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private int <AnimatedGlassTime>k__BackingField; //Field offset: 0x50

	public private PooledLoadedComponentContent<CompositeBreakableAnimationView> AnimatedGlass
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CompositeBreakableAnimationView> AnimatedGlassFrame
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int AnimatedGlassTime
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Switch KinematicDoorWwiseSwitch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DoorViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CompositeBreakableAnimationView> get_AnimatedGlass() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CompositeBreakableAnimationView> get_AnimatedGlassFrame() { }

	[CompilerGenerated]
	public int get_AnimatedGlassTime() { }

	[CompilerGenerated]
	public Switch get_KinematicDoorWwiseSwitch() { }

	[CompilerGenerated]
	private void set_AnimatedGlass(PooledLoadedComponentContent<CompositeBreakableAnimationView> value) { }

	[CompilerGenerated]
	private void set_AnimatedGlassFrame(PooledLoadedComponentContent<CompositeBreakableAnimationView> value) { }

	[CompilerGenerated]
	private void set_AnimatedGlassTime(int value) { }

	[CompilerGenerated]
	private void set_KinematicDoorWwiseSwitch(Switch value) { }

}

