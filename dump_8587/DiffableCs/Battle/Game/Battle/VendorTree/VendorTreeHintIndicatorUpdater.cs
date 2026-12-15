namespace Game.Battle.VendorTree;

public class VendorTreeHintIndicatorUpdater : IUpdater
{
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x10
	private readonly NewContentIndicatorView _indicatorView; //Field offset: 0x18
	private Nullable<Boolean> _isIndicatorActive; //Field offset: 0x20

	public VendorTreeHintIndicatorUpdater(PlayerPrefsModel playerPrefsModel, NewContentIndicatorView indicatorView) { }

	public override void Update() { }

}

