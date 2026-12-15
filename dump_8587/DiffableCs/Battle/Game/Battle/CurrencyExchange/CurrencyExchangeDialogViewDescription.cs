namespace Game.Battle.CurrencyExchange;

[CreateAssetMenu(fileName = "CurrencyExchangeDialogViewDescription", menuName = "ScriptableObjects/ViewDescription/CurrencyExchangeDialogViewDescription", order = 0)]
public class CurrencyExchangeDialogViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Верхняя граница графиков. Должна покрывать серверный CurrencyExchangeRateConfig.ExchangeRateMax с учетом ExchangeRateGap, иначе линия уйдет за верхний край")]
	private int <GraphVerticalMaxValue>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private int <GraphVerticalSegments>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	[Space]
	[Tooltip("Шаг сетки дневного графика. Определяет, по каким точкам семплируется Rates, должен делить сутки нацело")]
	private int <DailyGraphIntervalHours>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private int <DailyGraphLabelIntervalHours>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Формат подписи по TimeSpan, двоеточие экранируется: hh\\:mm")]
	private string <DailyGraphLabelFormat>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Space]
	[Tooltip("Шаг сетки полного графика. Определяет, по каким точкам семплируется Rates")]
	private int <FullTimeGraphIntervalHours>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private int <FullTimeGraphLabelIntervalHours>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Формат подписи по DateTime")]
	private string <FullTimeGraphLabelFormat>k__BackingField; //Field offset: 0x38

	public private int DailyGraphIntervalHours
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string DailyGraphLabelFormat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int DailyGraphLabelIntervalHours
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int FullTimeGraphIntervalHours
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string FullTimeGraphLabelFormat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int FullTimeGraphLabelIntervalHours
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int GraphVerticalMaxValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int GraphVerticalSegments
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public CurrencyExchangeDialogViewDescription() { }

	[CompilerGenerated]
	public int get_DailyGraphIntervalHours() { }

	[CompilerGenerated]
	public string get_DailyGraphLabelFormat() { }

	[CompilerGenerated]
	public int get_DailyGraphLabelIntervalHours() { }

	[CompilerGenerated]
	public int get_FullTimeGraphIntervalHours() { }

	[CompilerGenerated]
	public string get_FullTimeGraphLabelFormat() { }

	[CompilerGenerated]
	public int get_FullTimeGraphLabelIntervalHours() { }

	[CompilerGenerated]
	public int get_GraphVerticalMaxValue() { }

	[CompilerGenerated]
	public int get_GraphVerticalSegments() { }

	[CompilerGenerated]
	private void set_DailyGraphIntervalHours(int value) { }

	[CompilerGenerated]
	private void set_DailyGraphLabelFormat(string value) { }

	[CompilerGenerated]
	private void set_DailyGraphLabelIntervalHours(int value) { }

	[CompilerGenerated]
	private void set_FullTimeGraphIntervalHours(int value) { }

	[CompilerGenerated]
	private void set_FullTimeGraphLabelFormat(string value) { }

	[CompilerGenerated]
	private void set_FullTimeGraphLabelIntervalHours(int value) { }

	[CompilerGenerated]
	private void set_GraphVerticalMaxValue(int value) { }

	[CompilerGenerated]
	private void set_GraphVerticalSegments(int value) { }

}

