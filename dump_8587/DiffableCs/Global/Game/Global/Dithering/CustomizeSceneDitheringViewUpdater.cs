namespace Game.Global.Dithering;

public class CustomizeSceneDitheringViewUpdater : IUpdater
{
	private readonly DitheringModel _ditheringModel; //Field offset: 0x10
	private readonly Func<IDitheringView> _getDitheringView; //Field offset: 0x18
	private IDitheringView _oldDitheringView; //Field offset: 0x20

	public CustomizeSceneDitheringViewUpdater(DitheringModel ditheringModel, Func<IDitheringView> getDitheringView, IRegisterDisposable registerDisposable, bool needRegisterDisposable) { }

	public override void Update() { }

}

