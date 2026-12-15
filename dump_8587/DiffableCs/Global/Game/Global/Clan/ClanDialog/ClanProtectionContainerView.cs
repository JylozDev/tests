namespace Game.Global.Clan.ClanDialog;

public class ClanProtectionContainerView : MonoBehaviour
{
	internal enum ClanProtectionState : int
	{
		Complete = 0,
		Time = 1,
		Hide = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <ConquestObjectsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<Int32> <LaunderingSpeed>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <ConquestSectorsCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private TextMeshProUGUI <TaxInfo>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Transform <Container>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private StateGroup _hasLinesState; //Field offset: 0x48
	[EnumInfo(typeof(ClanProtectionState))]
	[SerializeField]
	private EnumStateElement<ClanProtectionState> _timeState; //Field offset: 0x50

	public private TextMeshProUGUI ConquestObjectsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI ConquestSectorsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform Container
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextLabel<Int32> LaunderingSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TextMeshProUGUI TaxInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanProtectionContainerView() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_ConquestObjectsCount() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_ConquestSectorsCount() { }

	[CompilerGenerated]
	public Transform get_Container() { }

	[CompilerGenerated]
	public TextLabel<Int32> get_LaunderingSpeed() { }

	[CompilerGenerated]
	public TextMeshProUGUI get_TaxInfo() { }

	[CompilerGenerated]
	private void set_ConquestObjectsCount(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_ConquestSectorsCount(TextMeshProUGUI value) { }

	[CompilerGenerated]
	private void set_Container(Transform value) { }

	[CompilerGenerated]
	private void set_LaunderingSpeed(TextLabel<Int32> value) { }

	[CompilerGenerated]
	private void set_TaxInfo(TextMeshProUGUI value) { }

	public void SetHasLines(bool value) { }

	public void SetShowTime(ClanProtectionState value) { }

}

