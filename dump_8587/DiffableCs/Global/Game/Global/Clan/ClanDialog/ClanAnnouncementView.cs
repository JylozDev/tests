namespace Game.Global.Clan.ClanDialog;

public class ClanAnnouncementView : MonoBehaviour
{
	private enum State : int
	{
		Default = 0,
		Edit = 1,
		Placeholder = 2,
	}

	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Edit>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Save>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Cancel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private InputFieldWithLimitCounterView <InputField>k__BackingField; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI _label; //Field offset: 0x40
	[SerializeField]
	private StateGroup _editState; //Field offset: 0x48
	private bool _isEdit; //Field offset: 0x50
	private bool _isLabelEmpty; //Field offset: 0x51

	public private CompositeButtonView Cancel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Edit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InputFieldWithLimitCounterView InputField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Save
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanAnnouncementView() { }

	[CompilerGenerated]
	public CompositeButtonView get_Cancel() { }

	[CompilerGenerated]
	public CompositeButtonView get_Edit() { }

	[CompilerGenerated]
	public InputFieldWithLimitCounterView get_InputField() { }

	[CompilerGenerated]
	public CompositeButtonView get_Save() { }

	[CompilerGenerated]
	private void set_Cancel(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Edit(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_InputField(InputFieldWithLimitCounterView value) { }

	[CompilerGenerated]
	private void set_Save(CompositeButtonView value) { }

	public void SetEdit(bool value) { }

	public void SetLabel(string label) { }

	private void UpdateState() { }

}

