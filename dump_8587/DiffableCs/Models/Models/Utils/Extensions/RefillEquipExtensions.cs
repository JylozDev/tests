namespace Models.Utils.Extensions;

public static class RefillEquipExtensions
{

	public static bool TryGetInteractableObject(int entityId, Dictionary<Int32, VehicleModel> vehicles, Dictionary<Int32, CopEquipBoxModel> copEquipBoxes, Dictionary<Int32, BreachEntityModel> breachEntities, out InteractableObjectOpenedModel interactableObject) { }

	public static bool TryGetInteractableObjectForCleanup(int entityId, Dictionary<Int32, VehicleModel> vehicles, Dictionary<Int32, CopEquipBoxModel> copEquipBoxes, out InteractableObjectOpenedModel interactableObject) { }

	public static bool TryGetInteractEntityId(int entityId, Dictionary<Int32, VehicleModel> vehicles, Dictionary<Int32, CopEquipBoxModel> copEquipBoxes, Dictionary<Int32, BreachEntityModel> breachEntities, out int interactEntityId) { }

}

