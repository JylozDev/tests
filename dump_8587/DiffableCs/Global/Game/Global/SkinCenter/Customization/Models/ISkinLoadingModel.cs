namespace Game.Global.SkinCenter.Customization.Models;

public interface ISkinLoadingModel
{

	public bool IsLoaded
	{
		 get { } //Length: 0
	}

	public bool IsLoading
	{
		 get { } //Length: 0
	}

	public Task LoadingTask
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int LoadingVersion
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public CustomizationAwaitingMode Mode
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public SkinLoadingState State
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsLoaded() { }

	public bool get_IsLoading() { }

	public Task get_LoadingTask() { }

	public int get_LoadingVersion() { }

	public CustomizationAwaitingMode get_Mode() { }

	public SkinLoadingState get_State() { }

	public void set_LoadingTask(Task value) { }

	public void set_LoadingVersion(int value) { }

	public void set_Mode(CustomizationAwaitingMode value) { }

	public void set_State(SkinLoadingState value) { }

}

