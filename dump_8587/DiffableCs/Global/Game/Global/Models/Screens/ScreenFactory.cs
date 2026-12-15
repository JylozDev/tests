namespace Game.Global.Models.Screens;

public class ScreenFactory : IScreenFactory
{
	protected readonly Dictionary<IScreenModel, Func`1<ValueTuple`2<IUpdater, IRegisterDisposable>>> _dialogFactory; //Field offset: 0x10

	private override KeyCollection<IScreenModel, Func<ValueTuple`2<IUpdater, IRegisterDisposable>>> Game.Global.Models.Screens.IScreenFactory.Models
	{
		private get { } //Length: 68
	}

	public ScreenFactory() { }

	protected void Add(IScreenModel model, Func<ValueTuple`2<IUpdater, IRegisterDisposable>> action) { }

	public override bool Contains(IScreenModel key) { }

	private override ValueTuple<IUpdater, IRegisterDisposable> Game.Global.Models.Screens.IScreenFactory.Generate(IScreenModel model) { }

	private override KeyCollection<IScreenModel, Func<ValueTuple`2<IUpdater, IRegisterDisposable>>> Game.Global.Models.Screens.IScreenFactory.get_Models() { }

}

