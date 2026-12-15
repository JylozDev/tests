namespace Game.Global.UI.SliceScroll;

public class VerticalSliceScrollViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public VerticalSliceScrollViewUpdater<TItemView, TModel> <>4__this; //Field offset: 0x0
		public SliceScrollView sliceScrollView; //Field offset: 0x0

		public <>c__DisplayClass14_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private readonly List<IDisposableContent`1<TItemView>> <ViewsContent>k__BackingField; //Field offset: 0x0
	private readonly RectTransform _gridRectTransform; //Field offset: 0x0
	private readonly List<TModel> _models; //Field offset: 0x0
	private readonly SliceScrollView _sliceScrollView; //Field offset: 0x0
	private readonly IComponentInstantiateContent<TItemView> _itemsInstantiateContent; //Field offset: 0x0
	private readonly Action<TItemView, TModel> _updateView; //Field offset: 0x0
	private readonly Action<TItemView> _clearView; //Field offset: 0x0
	private int _modelsCount; //Field offset: 0x0
	private Vector2 _cellSize; //Field offset: 0x0
	private Vector2 _cellSpacing; //Field offset: 0x0
	private int _ySliceIndex; //Field offset: 0x0
	private Vector2Int _slicedCellsCount; //Field offset: 0x0

	public List<IDisposableContent`1<TItemView>> ViewsContent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VerticalSliceScrollViewUpdater`2(List<TModel> models, SliceScrollView sliceScrollView, IComponentInstantiateContent<TItemView> itemsInstantiateContent, Action<TItemView, TModel> updateView, Action<TItemView> clearView, IRegisterDisposable registerDisposable) { }

	private void GenerateOrDisposeItemViews() { }

	[CompilerGenerated]
	public List<IDisposableContent`1<TItemView>> get_ViewsContent() { }

	private void PutModelsIntoItemViews() { }

	public override void Update() { }

	private void UpdateContentViewSizeDelta() { }

	private void UpdateGridViewAnchoredPosition() { }

	private void UpdateSlicedCellsCount() { }

	private void UpdateSliceYIndex() { }

}

