namespace Game.Global.UI.SkinCenter;

public class SkinCenterResetScrollViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sizeDelta", "normalizedPosition"})]
	private readonly Dictionary<SkinCenterTab, ValueTuple`2<Vector2, Single>> _cachedScrollNormalizedPositions; //Field offset: 0x18
	private readonly ScrollRect _scrollView; //Field offset: 0x20
	private readonly GameObject _scrollGameObject; //Field offset: 0x28
	private SkinCenterTab _lastTab; //Field offset: 0x30
	private bool _needReset; //Field offset: 0x38

	public SkinCenterResetScrollViewUpdater(SkinCenterDialogModel dialogModel, Dictionary<SkinCenterTab, ValueTuple`2<Vector2, Single>> cachedScrollNormalizedPositions, ScrollRect scrollView) { }

	private void ResetScroll() { }

	public override void Update() { }

}

