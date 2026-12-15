namespace Game.Battle.Inventory;

public class InventoryDialogFooterView : MonoBehaviour
{
	[SerializeField]
	private TextLabel<String, String> _owner; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <CompositeButton>k__BackingField; //Field offset: 0x28

	public private CompositeButtonView CompositeButton
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public InventoryDialogFooterView() { }

	[CompilerGenerated]
	public CompositeButtonView get_CompositeButton() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_CompositeButton(CompositeButtonView value) { }

	public void SetOwner(string tag, string playerName) { }

}

