namespace Game.Global.Models.Screens;

public interface IScreenFactory
{

	public KeyCollection<IScreenModel, Func<ValueTuple`2<IUpdater, IRegisterDisposable>>> Models
	{
		 get { } //Length: 0
	}

	public bool Contains(IScreenModel key) { }

	public ValueTuple<IUpdater, IRegisterDisposable> Generate(IScreenModel model) { }

	public KeyCollection<IScreenModel, Func<ValueTuple`2<IUpdater, IRegisterDisposable>>> get_Models() { }

}

