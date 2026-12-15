namespace Models.Data;

public class RouletteData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RouletteBetDescription, RouletteBetData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal RouletteBetData <.ctor>b__0_0(RouletteBetDescription _) { }

	}

	[CompilerGenerated]
	private readonly LocationRouletteDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DictionaryData<RouletteBetDescription, RouletteBetData> <BetsData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IntData <WinningNumber>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<RoulettePhaseDescription> <Phase>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <PhaseEndTs>k__BackingField; //Field offset: 0x40

	public DictionaryData<RouletteBetDescription, RouletteBetData> BetsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationRouletteDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<RoulettePhaseDescription> Phase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> PhaseEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IntData WinningNumber
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RouletteData(LocationRouletteDescription description) { }

	[CompilerGenerated]
	public DictionaryData<RouletteBetDescription, RouletteBetData> get_BetsData() { }

	[CompilerGenerated]
	public LocationRouletteDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<RoulettePhaseDescription> get_Phase() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_PhaseEndTs() { }

	[CompilerGenerated]
	public IntData get_WinningNumber() { }

}

