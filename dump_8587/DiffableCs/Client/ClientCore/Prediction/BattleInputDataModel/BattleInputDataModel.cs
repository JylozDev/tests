namespace ClientCore.Prediction.BattleInputDataModel;

public class BattleInputDataModel : IBattleInputDataModel
{
	[CompilerGenerated]
	private bool <HasNewInputData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private BattleInputData <InputData>k__BackingField; //Field offset: 0x18

	public private override bool HasNewInputData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override BattleInputData InputData
	{
		[CompilerGenerated]
		 get { } //Length: 154
		[CompilerGenerated]
		private set { } //Length: 155
	}

	public BattleInputDataModel() { }

	public override void Clear() { }

	private override void ClientCore.Prediction.BattleInputDataModel.IBattleInputDataModel.SetNew(in BattleInputData inputData) { }

	[CompilerGenerated]
	public override bool get_HasNewInputData() { }

	[CompilerGenerated]
	public override BattleInputData get_InputData() { }

	[CompilerGenerated]
	private void set_HasNewInputData(bool value) { }

	[CompilerGenerated]
	private void set_InputData(BattleInputData value) { }

	public void SetNew(in BattleInputData inputData) { }

}

