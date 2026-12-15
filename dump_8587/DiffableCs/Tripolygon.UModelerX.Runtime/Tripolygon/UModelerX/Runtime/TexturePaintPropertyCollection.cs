namespace Tripolygon.UModelerX.Runtime;

[DefaultMember("Item")]
public sealed class TexturePaintPropertyCollection : IList<TexturePaintProperty>, ICollection<TexturePaintProperty>, IEnumerable<TexturePaintProperty>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public string channelName; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <get_Item>b__0(TexturePaintProperty item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public string channelName; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <Contains>b__0(TexturePaintProperty item) { }

	}

	private readonly List<TexturePaintProperty> items; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 60
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public override TexturePaintProperty Item
	{
		 get { } //Length: 81
		 set { } //Length: 97
	}

	public TexturePaintProperty Item
	{
		 get { } //Length: 209
	}

	public TexturePaintPropertyCollection(List<TexturePaintProperty> propertyList) { }

	public override void Add(TexturePaintProperty item) { }

	public void AddRange(IEnumerable<TexturePaintProperty> collection) { }

	public override void Clear() { }

	public override bool Contains(TexturePaintProperty item) { }

	public bool Contains(string channelName) { }

	public override void CopyTo(TexturePaintProperty[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public TexturePaintProperty get_Item(string channelName) { }

	public override TexturePaintProperty get_Item(int index) { }

	public override IEnumerator<TexturePaintProperty> GetEnumerator() { }

	public override int IndexOf(TexturePaintProperty item) { }

	public override void Insert(int index, TexturePaintProperty item) { }

	public bool Remove(string channelName) { }

	public override bool Remove(TexturePaintProperty item) { }

	public override void RemoveAt(int index) { }

	public void ResolveAll(Func<TexturePaintProperty, TexturePaintProperty> func) { }

	public override void set_Item(int index, TexturePaintProperty value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

