namespace Game.Battle.Inventory;

public class InventoryItemCostView : MonoBehaviour, IItemEnoughMoneyView, IComponentContent
{
	[SerializeField]
	private GraphicsPalette _currentAmountPalette; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Money> _currentMoney; //Field offset: 0x28
	[SerializeField]
	private EnumStateElement<MoneyType> _moneyState; //Field offset: 0x30
	[SerializeField]
	private ColorStyleViewDescription _moneyColor; //Field offset: 0x38

	public InventoryItemCostView() { }

	public void ClearView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	public void SetCurrentCount(Money amount) { }

	public override void SetEnoughMoney(bool enough) { }

	public void SetMonetState(MoneyType moneyType) { }

	public void ShowCurrency(bool value) { }

}

