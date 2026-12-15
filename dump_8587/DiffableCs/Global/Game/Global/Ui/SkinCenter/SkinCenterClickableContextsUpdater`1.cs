namespace Game.Global.UI.SkinCenter;

public class SkinCenterClickableContextsUpdater : IUpdater
{
	private readonly List<T> _contextsModel; //Field offset: 0x0
	private readonly Action<T> _onItemClicked; //Field offset: 0x0
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x0

	public SkinCenterClickableContextsUpdater`1(List<T> contextsModel, Action<T> onItemClicked) { }

	public override void Update() { }

}

