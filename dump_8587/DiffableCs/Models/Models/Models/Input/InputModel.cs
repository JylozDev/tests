namespace Models.Models.Input;

public class InputModel
{
	private BattleInputData _inputData; //Field offset: 0x10
	private bool _hasInput; //Field offset: 0x108

	public InputModel() { }

	public void Clear() { }

	public void SetInput(in BattleInputData inputData) { }

	public bool TryGetInput(out BattleInputData inputData) { }

}

