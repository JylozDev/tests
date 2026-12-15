namespace Game.Global.UI;

public class ConditionDescriptionView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<LocalizedString, Money, Money> _itemAmountText; //Field offset: 0x20
	[SerializeField]
	private StateElementBase _hasItemCondition; //Field offset: 0x28

	public ConditionDescriptionView() { }

	public void Set(LocalizedString item, int count, int needCount, Currency currency) { }

}

