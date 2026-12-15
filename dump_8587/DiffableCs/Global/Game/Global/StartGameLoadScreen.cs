namespace Game.Global;

public class StartGameLoadScreen : ILoadScreen
{

	public override bool NeedWaitReady
	{
		 get { } //Length: 3
	}

	public StartGameLoadScreen() { }

	public override bool get_NeedWaitReady() { }

	public virtual string ToString() { }

}

