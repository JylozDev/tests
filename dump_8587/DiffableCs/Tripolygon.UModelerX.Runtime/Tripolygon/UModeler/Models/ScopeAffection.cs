namespace Tripolygon.UModeler.Models;

internal class ScopeAffection : IDisposable
{
	private readonly List<ScopeAffectionInfo> propertyScopeInfoList; //Field offset: 0x10
	private readonly PropertyInstance instance; //Field offset: 0x18
	private readonly Action<ScopeAffectionInfo> action; //Field offset: 0x20
	private bool isDisposed; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x30

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ScopeAffection(PropertyInstance instance, PropertyInfo propertyInfo, Action<ScopeAffectionInfo> action) { }

	public void Add(ScopeAffectionInfo propertyScopeInfo) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	private void Target_PropertyChanged(object sender, PropertyChangedEventArgs e) { }

}

