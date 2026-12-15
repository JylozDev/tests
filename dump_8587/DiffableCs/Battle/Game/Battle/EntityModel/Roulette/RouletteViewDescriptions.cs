namespace Game.Battle.EntityModel.Roulette;

public class RouletteViewDescriptions : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private Text <RollPhaseNotification>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <NoWinnersNotification>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Text <NeedToTakeRewardNotification>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Money> <BetLimitReachedNotification>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Text<Money> <BigWinNotification>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Money> <MyBetLabel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<String, Money> <CharacterBetLabel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Настройки колеса")]
	[SerializeField]
	private float <WinnerNumberTileLeftToShow>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private int <ListOfBetsMaxRows>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	[Header("Настройки фишек")]
	[SerializeField]
	private float <ChipNoiseChanging>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private int <ChipsStackCount>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	[SerializeField]
	private Vector2 <ChipsMaxOffset>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private float <ChipsMaxRotationOffset>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <ChipsNoiseScale>k__BackingField; //Field offset: 0x6C

	public private ReadOnly<Money> BetLimitReachedNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private Text<Money> BigWinNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnly<String, Money> CharacterBetLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private float ChipNoiseChanging
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector2 ChipsMaxOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private float ChipsMaxRotationOffset
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Vector3 ChipsNoiseScale
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private int ChipsStackCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int ListOfBetsMaxRows
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ReadOnly<Money> MyBetLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private Text NeedToTakeRewardNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text NoWinnersNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text RollPhaseNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float WinnerNumberTileLeftToShow
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public RouletteViewDescriptions() { }

	[CompilerGenerated]
	public ReadOnly<Money> get_BetLimitReachedNotification() { }

	[CompilerGenerated]
	public Text<Money> get_BigWinNotification() { }

	[CompilerGenerated]
	public ReadOnly<String, Money> get_CharacterBetLabel() { }

	[CompilerGenerated]
	public float get_ChipNoiseChanging() { }

	[CompilerGenerated]
	public Vector2 get_ChipsMaxOffset() { }

	[CompilerGenerated]
	public float get_ChipsMaxRotationOffset() { }

	[CompilerGenerated]
	public Vector3 get_ChipsNoiseScale() { }

	[CompilerGenerated]
	public int get_ChipsStackCount() { }

	[CompilerGenerated]
	public int get_ListOfBetsMaxRows() { }

	[CompilerGenerated]
	public ReadOnly<Money> get_MyBetLabel() { }

	[CompilerGenerated]
	public Text get_NeedToTakeRewardNotification() { }

	[CompilerGenerated]
	public Text get_NoWinnersNotification() { }

	[CompilerGenerated]
	public Text get_RollPhaseNotification() { }

	[CompilerGenerated]
	public float get_WinnerNumberTileLeftToShow() { }

	[CompilerGenerated]
	private void set_BetLimitReachedNotification(ReadOnly<Money> value) { }

	[CompilerGenerated]
	private void set_BigWinNotification(Text<Money> value) { }

	[CompilerGenerated]
	private void set_CharacterBetLabel(ReadOnly<String, Money> value) { }

	[CompilerGenerated]
	private void set_ChipNoiseChanging(float value) { }

	[CompilerGenerated]
	private void set_ChipsMaxOffset(Vector2 value) { }

	[CompilerGenerated]
	private void set_ChipsMaxRotationOffset(float value) { }

	[CompilerGenerated]
	private void set_ChipsNoiseScale(Vector3 value) { }

	[CompilerGenerated]
	private void set_ChipsStackCount(int value) { }

	[CompilerGenerated]
	private void set_ListOfBetsMaxRows(int value) { }

	[CompilerGenerated]
	private void set_MyBetLabel(ReadOnly<Money> value) { }

	[CompilerGenerated]
	private void set_NeedToTakeRewardNotification(Text value) { }

	[CompilerGenerated]
	private void set_NoWinnersNotification(Text value) { }

	[CompilerGenerated]
	private void set_RollPhaseNotification(Text value) { }

	[CompilerGenerated]
	private void set_WinnerNumberTileLeftToShow(float value) { }

}

