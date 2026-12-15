namespace Models.Models.GrenadeFlyPhysics;

public class GrenadeFlyPhysicsModel
{
	private readonly IPrimitiveData<Boolean> _isSleeping; //Field offset: 0x10
	[CompilerGenerated]
	private SimpleDotPhysicsState <State>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <CollisionsCount>k__BackingField; //Field offset: 0x1C

	public int CollisionsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSleeping
	{
		 get { } //Length: 70
	}

	public SimpleDotPhysicsState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public GrenadeFlyPhysicsModel(IPrimitiveData<Boolean> isSleeping) { }

	[CompilerGenerated]
	public int get_CollisionsCount() { }

	public bool get_IsSleeping() { }

	[CompilerGenerated]
	public SimpleDotPhysicsState get_State() { }

	[CompilerGenerated]
	public void set_CollisionsCount(int value) { }

	[CompilerGenerated]
	public void set_State(SimpleDotPhysicsState value) { }

	public void Sleep() { }

}

