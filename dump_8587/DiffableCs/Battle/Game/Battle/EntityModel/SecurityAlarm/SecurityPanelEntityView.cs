namespace Game.Battle.EntityModel.SecurityAlarm;

public class SecurityPanelEntityView : MonoBehaviour
{
	private bool _isHack; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private StateGroup <Status>k__BackingField; //Field offset: 0x30

	public private StateGroup Status
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SecurityPanelEntityView() { }

	[CompilerGenerated]
	public StateGroup get_Status() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_Status(StateGroup value) { }

	[CompilerGenerated]
	public void set_TargetObjectView(TargetObjectView value) { }

}

