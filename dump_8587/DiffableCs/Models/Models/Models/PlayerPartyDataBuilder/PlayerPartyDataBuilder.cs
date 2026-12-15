namespace Models.Models.PlayerPartyDataBuilder;

public class PlayerPartyDataBuilder : IPlayerPartyDataBuilder
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public Dictionary<PartyMemberSlotDescription, Int32> slotToEntity; //Field offset: 0x10
		public WorldEntitiesModel worldEntitiesModel; //Field offset: 0x18
		public IDictionary<Int32, BattleCharacterData> charactersData; //Field offset: 0x20
		public IDictionary<Int32, PlayerBattleData> playersData; //Field offset: 0x28
		public PlayerPartyDataBuilder <>4__this; //Field offset: 0x30
		public OccupiedCharacterSlotsModel occupiedCharacterSlotsModel; //Field offset: 0x38

		public <>c__DisplayClass5_0() { }

		internal BattlePartyMemberData <BuildPartyData>b__0(PartyMemberSlotDescription description) { }

	}

	private readonly LocationBoundsModel _locationBoundsModel; //Field offset: 0x10
	private readonly LocationDescription _locationDescription; //Field offset: 0x18
	private readonly ReadOnlyEnum<PartyMemberSlotDescription> _enum; //Field offset: 0x20

	public PlayerPartyDataBuilder(LocationBoundsModel locationBoundsModel, LocationDescription locationDescription) { }

	[CompilerGenerated]
	private BattlePartyMemberData <BuildNoPartyData>b__7_0(PartyMemberSlotDescription _) { }

	[CompilerGenerated]
	private BattlePartyMemberData <BuildSingleMemberPartyData>b__6_0(PartyMemberSlotDescription _) { }

	public override PlayerPartyData BuildClientData() { }

	private static ReadOnlyEnum<PartyMemberSlotDescription> BuildEnum() { }

	public override PlayerPartyData BuildNoPartyData() { }

	public override PlayerPartyData BuildPartyData(int playerEntityId, BattlePartyData partyData, IEnumerable<Int32> partyMembers, IDictionary<Int32, BattleCharacterData> charactersData, IDictionary<Int32, PlayerBattleData> playersData, WorldEntitiesModel worldEntitiesModel, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel) { }

	public override PlayerPartyData BuildSingleMemberPartyData(BattlePartyData partyData) { }

	private ValueTuple<IPrimitiveData`1<Int32>, IPrimitiveData`1<Int32>, IPrimitiveData`1<Int32>, IPrimitiveData`1<Int32>> BuildTransformData() { }

}

