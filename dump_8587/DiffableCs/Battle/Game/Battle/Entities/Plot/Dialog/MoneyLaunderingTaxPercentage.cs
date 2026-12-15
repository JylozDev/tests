namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingTaxPercentage
{
	[SerializeField]
	private TextLabel<Int32> _textLabel; //Field offset: 0x10
	[SerializeField]
	private Graphic _graphic; //Field offset: 0x18
	[SerializeField]
	private Color _hasOwnerColor; //Field offset: 0x20
	[SerializeField]
	private Color _noOwnerColor; //Field offset: 0x30

	public MoneyLaunderingTaxPercentage() { }

	public void Set(int item) { }

	public void SetColorBasedOnSettlementState(bool hasSettlementOwner) { }

}

