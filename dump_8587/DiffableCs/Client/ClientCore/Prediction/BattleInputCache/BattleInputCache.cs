namespace ClientCore.Prediction.BattleInputCache;

public class BattleInputCache : IBattleInputCache
{
	private BattleInputData _previousInput; //Field offset: 0x10
	private BattleInputData _currentInput; //Field offset: 0x108

	public override BattleInputData CurrentInput
	{
		 get { } //Length: 157
	}

	public override BattleInputData PreviousInput
	{
		 get { } //Length: 154
	}

	public BattleInputCache() { }

	private override void ClientCore.Prediction.BattleInputCache.IBattleInputCache.SetNewInput(in BattleInputData inputData) { }

	public override BattleInputData get_CurrentInput() { }

	public override BattleInputData get_PreviousInput() { }

	public void SetNewInput(in BattleInputData inputData) { }

}

