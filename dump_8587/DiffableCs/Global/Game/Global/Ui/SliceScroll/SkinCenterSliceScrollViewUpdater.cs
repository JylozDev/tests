namespace Game.Global.UI.SliceScroll;

public class SkinCenterSliceScrollViewUpdater : IUpdater
{
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x10
	private readonly VerticalSliceScrollViewUpdater<SkinCenterItemView, ISkinCenterItemContext> _sliceScrollViewUpdater; //Field offset: 0x18

	public SkinCenterSliceScrollViewUpdater(SkinCenterSceneModel skinCenterSceneModel, List<ISkinCenterItemContext> itemModels, SliceScrollView view, IComponentInstantiateContent<SkinCenterItemView> itemsInstantiateContent, IRegisterDisposable registerDisposable) { }

	private void ClearView(SkinCenterItemView itemView) { }

	public override void Update() { }

	private void UpdateView(SkinCenterItemView itemView, ISkinCenterItemContext model) { }

}

