namespace Game.Targets;

public interface ITargetObject
{

	public TargetHintObject TargetHintObject
	{
		 get { } //Length: 0
	}

	public TargetName TargetName
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public TargetHintObject get_TargetHintObject() { }

	public TargetName get_TargetName() { }

	public void set_TargetName(TargetName value) { }

}

