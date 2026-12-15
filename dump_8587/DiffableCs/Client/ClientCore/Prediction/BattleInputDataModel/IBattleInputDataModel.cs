namespace ClientCore.Prediction.BattleInputDataModel;

public interface IBattleInputDataModel
{

	public bool HasNewInputData
	{
		 get { } //Length: 0
	}

	public BattleInputData InputData
	{
		 get { } //Length: 0
	}

	public void Clear() { }

	public bool get_HasNewInputData() { }

	public BattleInputData get_InputData() { }

	public void SetNew(in BattleInputData inputData) { }

}

