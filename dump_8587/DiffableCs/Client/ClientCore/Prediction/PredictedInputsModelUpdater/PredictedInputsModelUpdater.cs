namespace ClientCore.Prediction.PredictedInputsModelUpdater;

public class PredictedInputsModelUpdater : IPredictedInputsModelUpdater
{
	private readonly IBattleInputDataModel _inputDataModel; //Field offset: 0x10
	private readonly IPredictedInputsModel _predictedInputsModel; //Field offset: 0x18

	public PredictedInputsModelUpdater(IBattleInputDataModel inputDataModel, IPredictedInputsModel predictedInputsModel) { }

	public override void Update() { }

}

