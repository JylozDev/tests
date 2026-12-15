namespace Tripolygon.UModeler.Models;

internal class PropertyInstance : SourceInstance
{

	public PropertyInstance(INotifyPropertyChanged instance) { }

	public PropertyInstance(Type staticType) { }

	public void AddPropertyChangedEventHandler(PropertyChangedEventHandler handler) { }

	public ValueTuple<PropertyInstance, MemberInfo> GetPropertyInstance(string sourceName) { }

	public void RemovePropertyChangedEventHandler(PropertyChangedEventHandler handler) { }

}

