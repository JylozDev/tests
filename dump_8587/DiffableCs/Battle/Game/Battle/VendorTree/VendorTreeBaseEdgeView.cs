namespace Game.Battle.VendorTree;

public abstract class VendorTreeBaseEdgeView : MonoBehaviour
{
	internal enum Unlock : int
	{
		Locked = 0,
		Unlocked = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<Unlock> <UnlockState>k__BackingField; //Field offset: 0x20
	private RectTransform _rectTransform; //Field offset: 0x28

	public RectTransform RectTransform
	{
		 get { } //Length: 181
	}

	public private EnumStateElement<Unlock> UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected VendorTreeBaseEdgeView() { }

	public RectTransform get_RectTransform() { }

	[CompilerGenerated]
	public EnumStateElement<Unlock> get_UnlockState() { }

	[CompilerGenerated]
	private void set_UnlockState(EnumStateElement<Unlock> value) { }

}

