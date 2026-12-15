namespace Models.Utils.EnumItem;

public abstract class MyEnumItem : EnumItem
{

	protected MyEnumItem(string id, int index) { }

	public virtual bool Equals(object obj) { }

	private bool Equals(MyEnumItem other) { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(MyEnumItem item1, MyEnumItem item2) { }

	public static bool op_Inequality(MyEnumItem item1, MyEnumItem item2) { }

}

