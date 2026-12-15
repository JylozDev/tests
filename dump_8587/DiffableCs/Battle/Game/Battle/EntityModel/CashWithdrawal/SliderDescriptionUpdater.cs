namespace Game.Battle.EntityModel.CashWithdrawal;

public class SliderDescriptionUpdater : IUpdater
{
	private readonly SliderInputFieldModel _model; //Field offset: 0x10
	private readonly Text<Money, Boolean> _description; //Field offset: 0x18
	private readonly int _maxAmount; //Field offset: 0x20

	public SliderDescriptionUpdater(SliderInputFieldModel model, Text<Money, Boolean> description, int maxAmount) { }

	public override void Update() { }

}

