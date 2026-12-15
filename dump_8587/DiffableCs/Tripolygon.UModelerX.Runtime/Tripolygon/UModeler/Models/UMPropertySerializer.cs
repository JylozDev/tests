namespace Tripolygon.UModeler.Models;

public sealed class UMPropertySerializer : IPropertySerializer
{
	private class ValueArrayInfo
	{
		public ValueInfo[] values; //Field offset: 0x10

		public ValueArrayInfo() { }

	}

	private struct ValueInfo
	{
		public string key; //Field offset: 0x0
		public int type; //Field offset: 0x8
		public string value; //Field offset: 0x10

		public static ValueInfo Create(string key, object value) { }

		private static int GetType(object value) { }

		public object GetValue() { }

		private static string ToString(object value) { }

	}

	private readonly Dictionary<String, Object> valueByKey; //Field offset: 0x10

	public override bool CanWrite
	{
		 get { } //Length: 3
	}

	public UMPropertySerializer() { }

	public override void DeleteValue(string key) { }

	public void FromJson(string json) { }

	public override bool get_CanWrite() { }

	public override object GetValue(string key, Type propertyType) { }

	public override void SetValue(string key, Type propertyType, object value) { }

	public string ToJson() { }

}

