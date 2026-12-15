namespace Models.Messages.Inventory.Take;

public class InventoryTakeMessage : Message
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPrimitiveData`1<Int32>> <>9__3_0; //Field offset: 0x8
		public static Func<InventoryTakeCommandData> <>9__3_1; //Field offset: 0x10
		public static Func<InventoryTakeCommandData, InventoryTakeCommand> <>9__5_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Int32> <.ctor>b__3_0() { }

		internal InventoryTakeCommandData <.ctor>b__3_1() { }

		internal InventoryTakeCommand <GetCommands>b__5_0(InventoryTakeCommandData command) { }

	}

	private readonly ListData<IPrimitiveData`1<Int32>> _entityIds; //Field offset: 0x20
	private readonly ListData<InventoryTakeCommandData> _commands; //Field offset: 0x28

	public int EntityIdsCount
	{
		 get { } //Length: 68
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public InventoryTakeMessage(List<Int32> entityIds, List<InventoryTakeCommand> commands) { }

	public InventoryTakeMessage() { }

	private void AddProperties() { }

	public int get_EntityIdsCount() { }

	public virtual string get_Type() { }

	public IEnumerable<InventoryTakeCommand> GetCommands() { }

	public int GetEntityId(int entityIdIndex) { }

	public int GetFirstEntityId() { }

}

