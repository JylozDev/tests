namespace ClientCore.Prediction.BattleInputCache;

public interface IBattleInputCache
{

	public BattleInputData CurrentInput
	{
		 get { } //Length: 0
	}

	public BattleInputData PreviousInput
	{
		 get { } //Length: 0
	}

	public BattleInputData get_CurrentInput() { }

	public BattleInputData get_PreviousInput() { }

	public void SetNewInput(in BattleInputData inputData) { }

}

