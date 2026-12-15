namespace Game.Shared;

public class MainMenuLoadScreen : ILoadScreen
{

	public override bool NeedWaitReady
	{
		 get { } //Length: 3
	}

	public MainMenuLoadScreen() { }

	public override bool get_NeedWaitReady() { }

	public virtual string ToString() { }

}

