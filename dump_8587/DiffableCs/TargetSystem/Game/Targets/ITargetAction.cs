namespace Game.Targets;

public interface ITargetAction
{

	public Action Action
	{
		 get { } //Length: 0
	}

	public int Priority
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Action get_Action() { }

	public int get_Priority() { }

	public void set_Priority(int value) { }

}

