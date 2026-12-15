namespace Game.Shared.Models;

public class LoadingModel
{
	[CompilerGenerated]
	private ILoadScreen <CurrentLoadScreen>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ILoadScreen <NeedLoadScreen>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private LoadingState <State>k__BackingField; //Field offset: 0x20

	public ILoadScreen CurrentLoadScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool HasScreen
	{
		 get { } //Length: 25
	}

	public bool IsVisible
	{
		 get { } //Length: 8
	}

	public ILoadScreen NeedLoadScreen
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LoadingState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LoadingModel() { }

	[CompilerGenerated]
	public ILoadScreen get_CurrentLoadScreen() { }

	public bool get_HasScreen() { }

	public bool get_IsVisible() { }

	[CompilerGenerated]
	public ILoadScreen get_NeedLoadScreen() { }

	[CompilerGenerated]
	public LoadingState get_State() { }

	[CompilerGenerated]
	public void set_CurrentLoadScreen(ILoadScreen value) { }

	[CompilerGenerated]
	public void set_NeedLoadScreen(ILoadScreen value) { }

	[CompilerGenerated]
	public void set_State(LoadingState value) { }

}

