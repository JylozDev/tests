namespace Game.Global.Clan.ClanDialog;

public class ClanLogsViewUpdater : IUpdater
{
	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ClanDialogModel _dialogModel; //Field offset: 0x18
	private readonly ClanDialogView _dialogView; //Field offset: 0x20
	private readonly List<IDisposable> _lines; //Field offset: 0x28
	private readonly ClanLogTypeViewDescriptions _clanLogTypeViewDescriptions; //Field offset: 0x30
	private readonly ClanConquestObjectTypeViewDescriptions _conquestObjectTypeViewDescriptions; //Field offset: 0x38
	private readonly SectorsViewDescription _conquestSectorViewDescriptions; //Field offset: 0x40
	private readonly ClanRankViewDescriptions _clanRankViewDescriptions; //Field offset: 0x48
	private readonly ClanLogsViewDescription _lineContent; //Field offset: 0x50
	private readonly GameSettingsModel _gameSettings; //Field offset: 0x58
	private readonly string _hiddenInfo; //Field offset: 0x60
	private ClanLogSlotDescription _lastLogSlot; //Field offset: 0x68
	private DateTime _currentDate; //Field offset: 0x70
	private DateTime _nowDate; //Field offset: 0x78
	private readonly INow _now; //Field offset: 0x80
	private Byte[] _lastLogData; //Field offset: 0x88
	private ClanTabs _lastTab; //Field offset: 0x90

	public ClanLogsViewUpdater(GlobalModel globalModel, ClanModel clanModel, ClanDialogModel dialogModel, ClanDialogView dialogView, GlobalScreenContent globalScreenContent, ClanLogsViewDescription lineContent, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__17_0() { }

	private IDisposable CreateAddCoinsEventContent(AddCoins addCoins) { }

	private IDisposable CreateCashEventContent(ClanLogValue logValue) { }

	private IDisposable CreateEventContent(ClanLogValue value) { }

	private IDisposable CreatePrimaryEventContent(ClanLogValue logValue) { }

	private IDisposable CreateSimpleEventContent(ClanLogValue logValue) { }

	private string GetLocalize(ClanLogValue value) { }

	public override void Update() { }

	private void UpdateLinesView() { }

	private void UpdateLineView(int slotIndex, ref int viewIndex) { }

}

