namespace Tripolygon.UModeler.Models;

internal class DependencyEvent : IDisposable
{
	private readonly DependencyTargetCollection dependencyTargets; //Field offset: 0x10
	private readonly PropertyInstance propertyInstance; //Field offset: 0x18
	private readonly Action<MemberInfo, Object[]> action; //Field offset: 0x20
	private EventInfo eventInfo; //Field offset: 0x28
	private SourceInstance sourceInstance; //Field offset: 0x30
	private MemberInfo sourceMemberInfo; //Field offset: 0x38
	private bool isDisposed; //Field offset: 0x40
	private bool isInvoking; //Field offset: 0x41
	[CompilerGenerated]
	private readonly string <SourceName>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <EventName>k__BackingField; //Field offset: 0x50

	public string EventName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal string Key
	{
		internal get { } //Length: 108
	}

	public SourceInstance SourceInstance
	{
		 get { } //Length: 5
	}

	public MemberInfo SourceMemberInfo
	{
		 get { } //Length: 5
	}

	public string SourceName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DependencyEvent(PropertyInstance propertyInstance, string sourceName, string eventName, Action<MemberInfo, Object[]> action) { }

	public DependencyEvent(SourceInstance sourceInstance, string eventName, Action<MemberInfo, Object[]> action) { }

	public void Add(int order, MemberInfo memberInfo) { }

	private void AddHandler(EventHandler handler) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public string get_EventName() { }

	internal string get_Key() { }

	public SourceInstance get_SourceInstance() { }

	public MemberInfo get_SourceMemberInfo() { }

	[CompilerGenerated]
	public string get_SourceName() { }

	private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	private void InvokeActionOnlyPropertyInfo() { }

	public void Refresh() { }

	private void RemoveHandler(EventHandler handler) { }

	private void SetEventInfo(EventInfo eventInfo) { }

	private void Source_EventInvoked(object sender, EventArgs e) { }

}

