namespace Game.Global.BattlePass;

public class BattlePassSeasonViewUpdater : IUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly BattlePassContentLoadingModel _battlePassContentLoadingModel; //Field offset: 0x18
	private readonly BattlePassViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly BattlePassBannerView _view; //Field offset: 0x28
	private bool _wasSet; //Field offset: 0x30
	private BattlePassDescription _battlePass; //Field offset: 0x38
	private BattlePassViewDescription _viewDescription; //Field offset: 0x40

	public BattlePassSeasonViewUpdater(INow now, BattlePassContentLoadingModel battlePassContentLoadingModel, BattlePassViewDescriptions viewDescriptions, BattlePassBannerView view) { }

	private void SetArt() { }

	private void SetSeason(long now, bool isSeasonActive) { }

	public override void Update() { }

}

