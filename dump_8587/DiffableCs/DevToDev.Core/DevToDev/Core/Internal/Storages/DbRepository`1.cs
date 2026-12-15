namespace DevToDev.Core.Internal.Storages;

internal class DbRepository : IRepository<TModel>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TModel> <>9; //Field offset: 0x0
		public static Func<TModel, Boolean> <>9__12_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateDirty>b__12_0(TModel x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public long id; //Field offset: 0x0

		public <>c__DisplayClass6_0() { }

		internal bool <Get>b__0(TModel x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public TModel entry; //Field offset: 0x0

		public <>c__DisplayClass7_0() { }

		internal bool <Contains>b__0(TModel x) { }

	}

	private readonly IDatabase database; //Field offset: 0x0
	private readonly string tableName; //Field offset: 0x0
	private readonly List<TModel> cache; //Field offset: 0x0
	private bool loaded; //Field offset: 0x0

	internal DbRepository`1(IDatabase database, string tableName) { }

	public override void Add(TModel entry) { }

	public override void Clear() { }

	public override bool Contains(TModel entry) { }

	private void EnsureLoaded() { }

	public override TModel Get(long id) { }

	public override TModel[] GetAll() { }

	public override bool Remove(TModel entry) { }

	public override void Update(TModel entry) { }

	public void UpdateDirty() { }

}

