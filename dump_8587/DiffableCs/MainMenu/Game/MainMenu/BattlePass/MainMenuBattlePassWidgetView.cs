namespace Game.MainMenu.BattlePass;

public class MainMenuBattlePassWidgetView : MonoBehaviour
{
	[SerializeField]
	private Image _art; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <Button>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private BattlePassSeasonHeaderView <Season>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private BattlePassCurrencyView <Currency>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private NewContentIndicatorView <RewardIndicator>k__BackingField; //Field offset: 0x40

	public private ClickButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BattlePassCurrencyView Currency
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NewContentIndicatorView RewardIndicator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BattlePassSeasonHeaderView Season
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MainMenuBattlePassWidgetView() { }

	[CompilerGenerated]
	public ClickButtonView get_Button() { }

	[CompilerGenerated]
	public BattlePassCurrencyView get_Currency() { }

	[CompilerGenerated]
	public NewContentIndicatorView get_RewardIndicator() { }

	[CompilerGenerated]
	public BattlePassSeasonHeaderView get_Season() { }

	[CompilerGenerated]
	private void set_Button(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_Currency(BattlePassCurrencyView value) { }

	[CompilerGenerated]
	private void set_RewardIndicator(NewContentIndicatorView value) { }

	[CompilerGenerated]
	private void set_Season(BattlePassSeasonHeaderView value) { }

	public void SetArt(Sprite sprite) { }

}

