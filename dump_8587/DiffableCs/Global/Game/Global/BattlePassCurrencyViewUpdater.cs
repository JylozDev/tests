namespace Game.Global;

public class BattlePassCurrencyViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _skinCenterDialogModel; //Field offset: 0x10
	private readonly Func<Int32> _getPoints; //Field offset: 0x18
	private readonly BattlePassCurrencyView _view; //Field offset: 0x20
	private bool _wasActive; //Field offset: 0x28

	private bool IsActive
	{
		private get { } //Length: 206
	}

	public BattlePassCurrencyViewUpdater(SkinCenterDialogModel skinCenterDialogModel, Func<Int32> getPoints, BattlePassCurrencyView view) { }

	private bool get_IsActive() { }

	public override void Update() { }

}

