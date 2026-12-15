namespace Game.Global.Clan.ClanDialog.AppointmentsContainer;

public class ClanAppointmentsContainer : MonoBehaviour
{
	internal enum EmptyState : int
	{
		None = 0,
		EmptyByCount = 1,
		EmptyByState = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private Transform <BetsContainer>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <ShowdownsContainer>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private StateElementBase _betsEmptyState; //Field offset: 0x30
	[SerializeField]
	private StateElementBase _showdownsEmptyState; //Field offset: 0x38

	public private Transform BetsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform ShowdownsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanAppointmentsContainer() { }

	[CompilerGenerated]
	public Transform get_BetsContainer() { }

	[CompilerGenerated]
	public Transform get_ShowdownsContainer() { }

	[CompilerGenerated]
	private void set_BetsContainer(Transform value) { }

	[CompilerGenerated]
	private void set_ShowdownsContainer(Transform value) { }

	public void SetBetsEmpty(EmptyState value) { }

	public void SetShowdownsEmpty(EmptyState value) { }

}

