using System;
using System.Text;
using EFT;
using EFT.InventoryLogic;

namespace LMSPFikaFix
{
    internal static class WornArmor
    {
        private static readonly EquipmentSlot[] ArmorEquipmentSlots =
        {
            EquipmentSlot.Headwear,
            EquipmentSlot.FaceCover,
            EquipmentSlot.Eyewear,
            EquipmentSlot.TacticalVest,
            EquipmentSlot.ArmorVest
        };

        internal static void OnItemMoved(Player player, Item item, ItemAddress location, bool added)
        {
            try
            {
                if (player == null || item == null || location == null)
                {
                    return;
                }

                InventoryEquipment equipment = player.InventoryController?.Inventory?.Equipment;
                if (equipment == null || !IsInsideArmorSlot(equipment, location))
                {
                    return;
                }
                
                player.RecalculateEquipmentParams();

                var worn = player._preAllocatedArmorComponents ?? new Il2CppSystem.Collections.Generic.List<ArmorComponent>();
                worn.Clear();

                foreach (EquipmentSlot slotName in ArmorEquipmentSlots)
                {
                    Item equippedItem = equipment.GetSlot(slotName)?.ContainedItem;
                    if (equippedItem == null) continue;

                    CollectArmorComponents(equippedItem, worn);
                }

                player._preAllocatedArmorComponents = worn;

                Plugin.LogSource.LogInfo(
                    $"{player.Profile?.Nickname}: {item.LocalizedShortName()} {(added ? "put in" : "taken out of")} " +
                    $"{Where(location)}, worn armor is now: {Describe(worn)}");

                Plugin.LogSource.LogInfo(
                    $"{player.Profile?.Nickname}: {item.LocalizedShortName()} {(added ? "put in" : "taken out of")} " +
                    $"{Where(location)}, worn armor is now: {Describe(worn)}");
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogError($"Could not refresh worn armor after moving {item?.LocalizedShortName()}: {ex}");
            }
        }

        private static void CollectArmorComponents(Item rootItem, Il2CppSystem.Collections.Generic.List<ArmorComponent> list)
        {
            if (rootItem == null) return;

            if (rootItem.Components != null)
            {
                for (int i = 0; i < rootItem.Components.Count; i++)
                {
                    var armor = rootItem.Components[i]?.TryCast<ArmorComponent>();
                    if (armor != null)
                    {
                        list.Add(armor);
                    }
                }
            }

            if (rootItem is CompoundItem compound && compound.AllSlots != null)
            {
                foreach (Slot slot in compound.AllSlots)
                {
                    if (slot?.ContainedItem != null)
                    {
                        CollectArmorComponents(slot.ContainedItem, list);
                    }
                }
            }
        }

        private static bool HasAnyArmorComponent(Item item)
        {
            if (item == null) return false;
            if (item.TryGetItemComponent<ArmorComponent>(out _)) return true;

            if (item is CompoundItem compound)
            {
                foreach (Slot slot in compound.AllSlots)
                {
                    if (slot?.ContainedItem != null && HasAnyArmorComponent(slot.ContainedItem))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool IsInsideArmorSlot(InventoryEquipment equipment, ItemAddress location)
        {
            foreach (ItemAddress address in location.GetAllParentLocations(onlyMerged: true))
            {
                foreach (EquipmentSlot slotName in ArmorEquipmentSlots)
                {
                    if (address.Container == equipment.GetSlot(slotName))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static string Where(ItemAddress location)
        {
            IContainer container = location.Container;
            if (container?.ParentItem is InventoryEquipment)
            {
                return $"the {container.ID} slot";
            }
            return $"{container?.ParentItem?.LocalizedShortName()} ({container?.ID})";
        }

        private static string Describe(Il2CppSystem.Collections.Generic.List<ArmorComponent> worn)
        {
            if (worn == null || worn.Count == 0)
            {
                return "none";
            }

            var sb = new StringBuilder();
            for (int i = 0; i < worn.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                ArmorComponent armor = worn[i];
                sb.Append($"{armor.Item.LocalizedShortName()} (class {armor.ArmorClass}, " +
                          $"{armor.Repairable.Durability:0.#}/{armor.Repairable.MaxDurability:0.#})");
            }
            return sb.ToString();
        }
    }
}