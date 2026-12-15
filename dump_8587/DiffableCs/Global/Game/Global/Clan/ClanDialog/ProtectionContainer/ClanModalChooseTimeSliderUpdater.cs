namespace Game.Global.Clan.ClanDialog.ProtectionContainer;

public class ClanModalChooseTimeSliderUpdater : IUpdater
{
	private readonly SliderTimeModel _sliderTimeModel; //Field offset: 0x10
	private readonly Text<TimeSpan> _currentTime; //Field offset: 0x18
	private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig; //Field offset: 0x20
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly ClanModel _clanModel; //Field offset: 0x38
	private int _value; //Field offset: 0x40

	public ClanModalChooseTimeSliderUpdater(SliderTimeModel sliderTimeModel, GlobalModel globalModel, Text<TimeSpan> currentTime, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig) { }

	public override void Update() { }

}

