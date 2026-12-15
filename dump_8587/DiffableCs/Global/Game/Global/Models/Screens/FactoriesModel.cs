namespace Game.Global.Models.Screens;

public class FactoriesModel
{
	private readonly HashSet<IScreenFactory> _factories; //Field offset: 0x10
	[CompilerGenerated]
	private IScreenFactory <NeedUnregister>k__BackingField; //Field offset: 0x18

	public HashSet<IScreenFactory> Factories
	{
		 get { } //Length: 5
	}

	public IScreenFactory NeedUnregister
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public FactoriesModel() { }

	public HashSet<IScreenFactory> get_Factories() { }

	[CompilerGenerated]
	public IScreenFactory get_NeedUnregister() { }

	private void LogModelsIntersection(IScreenFactory factory) { }

	public void Register(IScreenFactory factory) { }

	[CompilerGenerated]
	public void set_NeedUnregister(IScreenFactory value) { }

	public void Unregister() { }

}

