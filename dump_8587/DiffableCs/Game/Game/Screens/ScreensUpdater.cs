namespace Game.Screens;

public class ScreensUpdater : IUpdater
{
	private readonly FactoriesModel _model; //Field offset: 0x10
	private readonly ScreensModel _screensModel; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Updater", "Disposable"})]
	private readonly Dictionary<IScreenModel, ValueTuple`2<IUpdater, IDisposable>> _disposeModels; //Field offset: 0x20

	public ScreensUpdater(FactoriesModel model, ScreensModel screensModel) { }

	private void ApplyIntentions() { }

	private void CloseScreen(IScreenModel model) { }

	private void OpenScreen(IScreenFactory factory, IScreenModel model) { }

	public override void Update() { }

}

