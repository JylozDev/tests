namespace ClientCore.Prediction.PredictedInputsModel;

public class PredictedInputsModel : IPredictedInputsModel
{
	private readonly TimeModel _time; //Field offset: 0x10
	private readonly Queue<BattleInputData> _inputs; //Field offset: 0x18

	public override Enumerator<BattleInputData> Inputs
	{
		 get { } //Length: 210
	}

	public PredictedInputsModel(TimeModel time) { }

	public void AddInput(in BattleInputData inputData) { }

	private override void ClientCore.Prediction.PredictedInputsModel.IPredictedInputsModel.AddInput(in BattleInputData inputData) { }

	public override Enumerator<BattleInputData> get_Inputs() { }

	public override void RemoveOldInputs(long tickIndex) { }

}

