namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogListOfBetsViewUpdater : IUpdater
{
	private class ListOfBetsComparer : IComparer<ValueTuple`3<Boolean, Int32, Int32>>
	{

		public ListOfBetsComparer() { }

		public override int Compare(ValueTuple<Boolean, Int32, Int32> a, ValueTuple<Boolean, Int32, Int32> b) { }

	}

	private static readonly ListOfBetsComparer _comparer; //Field offset: 0x0
	private readonly RouletteDialogModel _dialogModel; //Field offset: 0x10
	private readonly PlayerEntityModel _player; //Field offset: 0x18
	private readonly RouletteDialogView _view; //Field offset: 0x20
	private readonly Text<Money> _myBetLabel; //Field offset: 0x28
	private readonly Text<String, Money> _characterBetLabel; //Field offset: 0x30
	private readonly StringBuilder _stringBuilder; //Field offset: 0x38
	private readonly LocalizedString _nameWithTagLabel; //Field offset: 0x40
	private readonly BattleModel _battleModel; //Field offset: 0x48
	private readonly GlobalModel _globalModel; //Field offset: 0x50
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"isMe", "money", "characterId"})]
	private readonly List<ValueTuple`3<Boolean, Int32, Int32>> _listOfBets; //Field offset: 0x58
	private readonly RouletteViewDescriptions _rouletteViewDescriptions; //Field offset: 0x60
	private RouletteBetDescription _wasHoverBet; //Field offset: 0x68
	private long _lastUpdateTickIndex; //Field offset: 0x70

	private static RouletteDialogListOfBetsViewUpdater() { }

	public RouletteDialogListOfBetsViewUpdater(RouletteDialogModel dialogModel, BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, RouletteDialogView view) { }

	private void FillListOfBets(KeyCollection<Int32, LongData> characters) { }

	private string ListOfBetsToString() { }

	public override void Update() { }

	private void UpdateListOfBets(long lastUpdateTickIndex) { }

}

