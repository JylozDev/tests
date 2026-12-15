namespace Game.Battle.TooltipMini;

public static class BattleTooltipMiniContext
{
	internal class InventoryItem : TooltipMiniContext, IEquatable<InventoryItem>
	{
		[CompilerGenerated]
		private readonly IItemMoveContext <Context>k__BackingField; //Field offset: 0x10

		public IItemMoveContext Context
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 77
		}

		public InventoryItem(IItemMoveContext Context) { }

		[CompilerGenerated]
		protected InventoryItem(InventoryItem original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual TooltipMiniContext <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out IItemMoveContext Context) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(TooltipMiniContext other) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(InventoryItem other) { }

		[CompilerGenerated]
		public IItemMoveContext get_Context() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(InventoryItem left, InventoryItem right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(InventoryItem left, InventoryItem right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_Context(IItemMoveContext value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}


}

