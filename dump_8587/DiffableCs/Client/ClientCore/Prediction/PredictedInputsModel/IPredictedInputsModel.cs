namespace ClientCore.Prediction.PredictedInputsModel;

public interface IPredictedInputsModel
{

	public Enumerator<BattleInputData> Inputs
	{
		 get { } //Length: 0
	}

	public void AddInput(in BattleInputData inputData) { }

	public Enumerator<BattleInputData> get_Inputs() { }

	public void RemoveOldInputs(long tickIndex) { }

}

