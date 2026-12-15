namespace Tripolygon.UModeler.Models;

public sealed class PropertiesObject : IDisposable
{
	private static readonly Dictionary<Type, ValidationAttributeCollection> validationAttributesByType; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<ScopeAffectionInfo> ScopeUpdated; //Field offset: 0x8
	private readonly ScopeAffectionCollection scopeAffections; //Field offset: 0x10
	private readonly DependencyEventCollection dependencyEvents; //Field offset: 0x18
	private readonly DependencyPropertyCollection dependencyProperties; //Field offset: 0x20
	private readonly PropertyInstance instance; //Field offset: 0x28
	private IDisposable initializer; //Field offset: 0x30
	private bool isDisposed; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsEnabled>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	private Action<String> PropertyChanged; //Field offset: 0x40

	public event Action<String> PropertyChanged
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	internal static event Action<ScopeAffectionInfo> ScopeUpdated
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	private static PropertiesObject() { }

	private PropertiesObject(PropertyInstance instance) { }

	public PropertiesObject(INotifyPropertyChanged obj) { }

	public PropertiesObject(Type staticType) { }

	[CompilerGenerated]
	public void add_PropertyChanged(Action<String> value) { }

	[CompilerGenerated]
	internal static void add_ScopeUpdated(Action<ScopeAffectionInfo> value) { }

	private static void CollectValidationAttributesAll(Type type) { }

	private bool CorrectValue(string propertyName, ref T value) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	public void Initialize() { }

	private void InvokeEventAction(MemberInfo obj, Object[] arguments) { }

	private void InvokePropertyAction(MemberInfo obj) { }

	private void InvokePropertyChangedEvent(string propertyName) { }

	private void InvokePropertyChangedMethod(T value, string propertyName) { }

	private void InvokePropertyChangingMethod(T value, string propertyName) { }

	private void InvokePropertyValidateMethod(T value, string propertyName) { }

	private void InvokeScopeAffectionAction(ScopeAffectionInfo scopeAffection) { }

	[CompilerGenerated]
	public void remove_PropertyChanged(Action<String> value) { }

	[CompilerGenerated]
	internal static void remove_ScopeUpdated(Action<ScopeAffectionInfo> value) { }

	[CompilerGenerated]
	public void set_IsEnabled(bool value) { }

	public void SetField(ref T field, T value, string propertyName, bool force) { }

	public void SetField(ref T field, T value, string propertyName) { }

	public void SetStringField(ref string field, string value, string propertyName) { }

}

