namespace Game.Global.Clan.ClanSettings;

public class ClanCellEmblemView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Button>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClanEmblemView <Emblem>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private StateGroup _selectState; //Field offset: 0x30

	public private CompositeButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanEmblemView Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanCellEmblemView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Button() { }

	[CompilerGenerated]
	public ClanEmblemView get_Emblem() { }

	[CompilerGenerated]
	private void set_Button(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Emblem(ClanEmblemView value) { }

	public void SetSelect(bool selected) { }

}

