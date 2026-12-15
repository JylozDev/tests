namespace Game.Global.UI.SkinCenter;

public class SkinCenterClickableContextsGroupUpdater : IUpdater
{
	private readonly List<SkinCenterItemsGroupModel> _groupModels; //Field offset: 0x10
	private readonly Action<ISkinCenterItemContext> _onItemClicked; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20

	public SkinCenterClickableContextsGroupUpdater(List<SkinCenterItemsGroupModel> groupModels, Action<ISkinCenterItemContext> onItemClicked) { }

	public override void Update() { }

}

