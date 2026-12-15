namespace System.Data.Common;

public class DbEnumerator : IEnumerator
{
	private sealed class DbColumnDescriptor : PropertyDescriptor
	{
		private int _ordinal; //Field offset: 0x88
		private Type _type; //Field offset: 0x90

		public virtual Type ComponentType
		{
			 get { } //Length: 77
		}

		public virtual bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public virtual Type PropertyType
		{
			 get { } //Length: 8
		}

		internal DbColumnDescriptor(int ordinal, string name, Type type) { }

		public virtual bool CanResetValue(object component) { }

		public virtual Type get_ComponentType() { }

		public virtual bool get_IsReadOnly() { }

		public virtual Type get_PropertyType() { }

		public virtual object GetValue(object component) { }

		public virtual void ResetValue(object component) { }

		public virtual void SetValue(object component, object value) { }

		public virtual bool ShouldSerializeValue(object component) { }

	}

	internal IDataReader _reader; //Field offset: 0x10
	internal DbDataRecord _current; //Field offset: 0x18
	internal SchemaInfo[] _schemaInfo; //Field offset: 0x20
	internal PropertyDescriptorCollection _descriptors; //Field offset: 0x28
	private FieldNameLookup _fieldNameLookup; //Field offset: 0x30
	private bool _closeReader; //Field offset: 0x38

	public override object Current
	{
		 get { } //Length: 5
	}

	public DbEnumerator(IDataReader reader, bool closeReader) { }

	private void BuildSchemaInfo() { }

	public override object get_Current() { }

	public override bool MoveNext() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public override void Reset() { }

}

