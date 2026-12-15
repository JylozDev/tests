namespace Models.Models.Inputs;

public class InputsModel : IEnumerable<BattleInputData>, IEnumerable
{
	private readonly Dictionary<Int64, BattleInputData> _inputs; //Field offset: 0x10

	public InputsModel() { }

	public void Add(long tickIndex, long inputTickIndex, in BattleInputData inputData) { }

	public override IEnumerator<BattleInputData> GetEnumerator() { }

	public void Remove(long tickIndex) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetInput(long tickIndex, out BattleInputData inputData) { }

}

