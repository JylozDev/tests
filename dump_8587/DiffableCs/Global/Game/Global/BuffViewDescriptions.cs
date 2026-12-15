namespace Game.Global;

public class BuffViewDescriptions : ScriptableObject
{
	[CompilerGenerated]
	[Header("Процентный бонус к выручке в грязном кэше для грабителя за продажу лута скупщику. Скейлится от авторитета.")]
	[SerializeField]
	[Space(5)]
	private BuffViewDescription <SellLootRevenueBonus>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Header("Процентный бонус к выручке в грязном кэше для грабителя за сдачу грузов. Скейлится от авторитета.")]
	[SerializeField]
	[Space(5)]
	private BuffViewDescription <CargoExchangeRevenueBonus>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Header("Бонус к выпадению добычи. Скейлится от авторитета")]
	[SerializeField]
	[Space(5)]
	private BuffViewDescription <FakeLootDropBonus>k__BackingField; //Field offset: 0x28

	public private BuffViewDescription CargoExchangeRevenueBonus
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuffViewDescription FakeLootDropBonus
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuffViewDescription SellLootRevenueBonus
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BuffViewDescriptions() { }

	[CompilerGenerated]
	public BuffViewDescription get_CargoExchangeRevenueBonus() { }

	[CompilerGenerated]
	public BuffViewDescription get_FakeLootDropBonus() { }

	[CompilerGenerated]
	public BuffViewDescription get_SellLootRevenueBonus() { }

	[CompilerGenerated]
	private void set_CargoExchangeRevenueBonus(BuffViewDescription value) { }

	[CompilerGenerated]
	private void set_FakeLootDropBonus(BuffViewDescription value) { }

	[CompilerGenerated]
	private void set_SellLootRevenueBonus(BuffViewDescription value) { }

}

