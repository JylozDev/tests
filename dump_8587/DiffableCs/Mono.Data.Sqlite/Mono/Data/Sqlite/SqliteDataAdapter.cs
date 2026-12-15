namespace Mono.Data.Sqlite;

[DefaultEvent("RowUpdated")]
[Designer("Microsoft.VSDesigner.Data.VS.SqlDataAdapterDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ToolboxItem("SQLite.Designer.SqliteDataAdapterToolboxItem, SQLite.Designer, Version=1.0.36.0, Culture=neutral, PublicKeyToken=db937bc2d44ff139")]
public sealed class SqliteDataAdapter : DbDataAdapter
{
	private static object _updatingEventPH; //Field offset: 0x0
	private static object _updatedEventPH; //Field offset: 0x8

	public event EventHandler<RowUpdatingEventArgs> RowUpdating
	{
		 add { } //Length: 704
		 remove { } //Length: 132
	}

	private static SqliteDataAdapter() { }

	public void add_RowUpdating(EventHandler<RowUpdatingEventArgs> value) { }

	internal static Delegate FindBuilder(MulticastDelegate mcd) { }

	public void remove_RowUpdating(EventHandler<RowUpdatingEventArgs> value) { }

}

