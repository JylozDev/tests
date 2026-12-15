namespace Game.Global.UI.SkinCenter;

public class CustomizeSceneLoadingIndicatorViewUpdater : IUpdater
{
	private readonly SkinCenterContainerView _view; //Field offset: 0x10
	private readonly ISkinLoadingModel[] _skinLoadingModels; //Field offset: 0x18

	public CustomizeSceneLoadingIndicatorViewUpdater(SkinCenterContainerView view, ISkinLoadingModel[] skinLoadingModels) { }

	public override void Update() { }

}

