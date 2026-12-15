namespace Game.Shared.Models.Screens;

public interface IScreenModel
{

	public IntentionScreen Intention
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsVisible
	{
		 get { } //Length: 0
	}

	public ScreenState ScreenState
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IntentionScreen get_Intention() { }

	public bool get_IsVisible() { }

	public ScreenState get_ScreenState() { }

	public void set_Intention(IntentionScreen value) { }

	public void set_ScreenState(ScreenState value) { }

}

