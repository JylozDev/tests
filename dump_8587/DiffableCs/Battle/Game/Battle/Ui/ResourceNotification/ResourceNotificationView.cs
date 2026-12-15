namespace Game.Battle.Ui.ResourceNotification;

public class ResourceNotificationView : MonoBehaviour
{
	private enum IconGroupStatus : int
	{
		Item = 0,
		Progress = 1,
		Total = 2,
		CopSalary = 3,
	}

	[SerializeField]
	private ImageExtend _icon; //Field offset: 0x20
	[SerializeField]
	private ImageExtend _shadowIcon; //Field offset: 0x28
	[SerializeField]
	private TextMeshProUGUI _count; //Field offset: 0x30
	[SerializeField]
	private TextMeshProUGUI _name; //Field offset: 0x38
	[SerializeField]
	public TweenGroup AddAnimation; //Field offset: 0x40
	[SerializeField]
	public TweenGroup RemoveAnimation; //Field offset: 0x48
	[SerializeField]
	private StateGroup _itemTypeStateGroup; //Field offset: 0x50
	[SerializeField]
	private StateGroup _itemStatusState; //Field offset: 0x58
	[SerializeField]
	private StateGroup _itemIconGroupState; //Field offset: 0x60
	[SerializeField]
	private RareView _decorRare; //Field offset: 0x68

	public ResourceNotificationView() { }

	private void SetBattlePassValue(ResourceNotificationMessage message) { }

	private void SetCashValue(ResourceNotificationMessage message) { }

	private void SetCopSalaryValue(ResourceNotificationMessage message) { }

	private void SetCumulativeItemValue(ResourceNotificationMessage message) { }

	private void SetItemValue(ResourceNotificationMessage message) { }

	public void SetValue(ResourceNotificationMessage message) { }

}

