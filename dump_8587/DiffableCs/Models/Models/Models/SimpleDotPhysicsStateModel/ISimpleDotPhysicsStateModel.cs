namespace Models.Models.SimpleDotPhysicsStateModel;

public interface ISimpleDotPhysicsStateModel
{

	public int CollisionsCount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public SimpleDotPhysicsState State
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int get_CollisionsCount() { }

	public SimpleDotPhysicsState get_State() { }

	public void set_CollisionsCount(int value) { }

	public void set_State(SimpleDotPhysicsState value) { }

}

