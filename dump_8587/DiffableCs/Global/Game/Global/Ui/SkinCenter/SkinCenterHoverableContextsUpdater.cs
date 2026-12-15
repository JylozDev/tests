namespace Game.Global.UI.SkinCenter;

public class SkinCenterHoverableContextsUpdater : IUpdater
{
	private readonly SkinCenterContextsModel _contextsModel; //Field offset: 0x10
	private readonly Action<ISkinCenterHoverContext> _onBeginHover; //Field offset: 0x18

	public SkinCenterHoverableContextsUpdater(SkinCenterContextsModel contextsModel, Action<ISkinCenterHoverContext> onBeginHover) { }

	public override void Update() { }

	private void UpdateContext(ISkinCenterHoverContext context) { }

}

