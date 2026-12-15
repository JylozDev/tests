namespace Game.Targets;

public abstract class TargetSubsystemFilter : ITargetSubsystem
{
	[CompilerGenerated]
	private ITargetObject <TargetObject>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ITargetProvider <TargetProvider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <Distance>k__BackingField; //Field offset: 0x20

	public private float Distance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private ITargetObject TargetObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ITargetProvider TargetProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected TargetSubsystemFilter() { }

	public abstract void Add(ITargetObject targetObject, ITargetProvider targetProvider, string debugId) { }

	public void Clear() { }

	[CompilerGenerated]
	public float get_Distance() { }

	[CompilerGenerated]
	public ITargetObject get_TargetObject() { }

	[CompilerGenerated]
	public ITargetProvider get_TargetProvider() { }

	public abstract void Remove(ITargetObject targetObject, ITargetProvider targetProvider) { }

	[CompilerGenerated]
	private void set_Distance(float value) { }

	[CompilerGenerated]
	private void set_TargetObject(ITargetObject value) { }

	[CompilerGenerated]
	private void set_TargetProvider(ITargetProvider value) { }

	protected abstract bool TryFindTarget(out ITargetObject targetObject, out ITargetProvider targetProvider, out float distance) { }

	public void UpdateTarget() { }

}

