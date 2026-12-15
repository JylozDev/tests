namespace Tripolygon.UModeler.Models;

internal class DependencyProperty : IDisposable
{
	private readonly DependencyTargetCollection dependencyTargets; //Field offset: 0x10
	private readonly PropertyInstance propertyInstance; //Field offset: 0x18
	private readonly Action<MemberInfo> action; //Field offset: 0x20
	private PropertyInfo propertyInfo; //Field offset: 0x28
	private PropertyInstance sourceInstance; //Field offset: 0x30
	private MemberInfo sourceMemberInfo; //Field offset: 0x38
	private bool isDisposed; //Field offset: 0x40
	private bool isInvoking; //Field offset: 0x41
	[CompilerGenerated]
	private readonly string <SourceName>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x50

	internal string Key
	{
		internal get { } //Length: 108
	}

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public DependencyProperty(PropertyInstance propertyInstance, string sourceName, string propertyName, Action<MemberInfo> action) { }

	public DependencyProperty(PropertyInstance sourceInstance, string propertyName, Action<MemberInfo> action) { }

	public void Add(int order, MemberInfo memberInfo) { }

	public override void Dispose() { }

	internal string get_Key() { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	public SourceInstance get_SourceInstance() { }

	public MemberInfo get_SourceMemberInfo() { }

	[CompilerGenerated]
	public string get_SourceName() { }

	private void Instance_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

	private void InvokeActionOnlyPropertyInfo() { }

	public void Refresh() { }

	private void RefreshSource() { }

	private void Source_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

}

