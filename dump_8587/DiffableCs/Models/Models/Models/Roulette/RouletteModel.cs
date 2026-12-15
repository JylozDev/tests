namespace Models.Models.Roulette;

public class RouletteModel
{
	public const int MaxAmountPerChip = 4095; //Field offset: 0x0
	private readonly RouletteData _data; //Field offset: 0x10
	private readonly Dictionary<Int32, HashSet`1<RouletteBetDescription>> _betsByCharacter; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<RoulettePhaseDescription> <Phase>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <PhaseEndTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <WinningNumber>k__BackingField; //Field offset: 0x30

	public int CharacterCount
	{
		 get { } //Length: 68
	}

	public IEnumerable<Int32> CharacterIds
	{
		 get { } //Length: 68
	}

	public LocationRouletteDescription Description
	{
		 get { } //Length: 27
	}

	public IPrimitiveModel<RoulettePhaseDescription> Phase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> PhaseEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> WinningNumber
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RouletteModel(RouletteData data) { }

	public void AddBet(RouletteBetDescription betDescription, int characterId, RouletteChipDescription chip, int amount) { }

	public void ClearBets() { }

	private static void Decode(long data, Span<Int32> values) { }

	private static long Encode(in Span<Int32>& values) { }

	public int get_CharacterCount() { }

	public IEnumerable<Int32> get_CharacterIds() { }

	public LocationRouletteDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveModel<RoulettePhaseDescription> get_Phase() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_PhaseEndTs() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_WinningNumber() { }

	private void GetOrCreateBetData(RouletteBetDescription betDescription, int characterId, out LongData characterBetData) { }

	public void RemoveBets(int characterId) { }

	public void RevokeAllCharacterBets(int characterId) { }

	public void RevokeCharacterBet(RouletteBetDescription betDescription, int characterId) { }

	public bool TryGetBetsByCharacter(int characterId, out HashSet<RouletteBetDescription>& bets) { }

	public bool TryGetBetValues(RouletteBetDescription betDescription, int characterId, Span<Int32> betValues) { }

	public bool TryGetCharactersByBet(RouletteBetDescription betDescription, out KeyCollection<Int32, LongData> characterIds) { }

}

