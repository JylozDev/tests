namespace Models.Models.SecurityPanel;

public class SecurityPanelModel
{
	private readonly IPrimitiveData<Boolean> _isHacked; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationPanelDescription <Description>k__BackingField; //Field offset: 0x18

	public LocationPanelDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHacked
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public SecurityPanelModel(IPrimitiveData<Boolean> isHacked, LocationPanelDescription description) { }

	[CompilerGenerated]
	public LocationPanelDescription get_Description() { }

	public bool get_IsHacked() { }

	public void set_IsHacked(bool value) { }

}

