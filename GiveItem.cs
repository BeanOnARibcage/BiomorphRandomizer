using Il2CppLDS.Framework.Inventory;
using Il2CppLDS.MindBreaker.Core;
using Il2CppLDS.MindBreaker.Data;
using UnityEngine;
using MelonLoader;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using System.Reflection;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using Il2CppLDS.Sardonyx.Actions;
using System.Collections.Generic;
using Il2CppLDS.Framework.Core;
using Il2CppPixelCrushers.DialogueSystem;
using Il2CppLDS.MindBreaker.UI;

namespace BiomorphRandomizer;

public static class ItemGiver {
	public static Scene APScene;
	public static GameObject APPickItemGO = null;
	public static InteractionPickItem APPickItem = null;
	public static ItemData APItemData = null;
	// use APPickItem for receiving items (subbing in the corresponding ItemData)
	// use APItemData for sending locations (putting it into the game's existing InteractionPickItem)
	
	public static bool BruisersReceived = false;
	public static Dictionary<long, long> ItemsBeforeLocations = new Dictionary<long, long>();
	// for item packets with a local location that hasn't been checked in the game yet
	// key is location ID and value is item ID
	public static int ScargatoCount = 0;
	
	public static bool CanGetItem() {
		try {
			return GameManager.CanUseInteractions && APPickItem != null;
		} catch (Il2CppException ie) when (ie.Message.StartsWith("System.NullReferenceException")) {
			return false; // This means the game is still initializing
		}
	}
	
	public static void GiveChip(Chips chip) {
		WeaponData chipData = InventoryHandler.ItemDatabase.Chips[(int)chip];
		InventoryHandler.UpdateItem((ItemData)chipData, 1);
	}
	
	public static void IntroGiveItemFromId(int id) {
		if (id < 1 || id > 5) {
			return;
		}
		ItemData item = null;
		if (id == 1) {
			item = InventoryHandler.ItemDatabase.RawMaterials;
		}
		if (id == 2) {
			item = InventoryHandler.ItemDatabase.Laurentium;
		}
		if (id == 3) {
			item = InventoryHandler.ItemDatabase.VitalModules;
		}
		if (id == 4) {
			item = InventoryHandler.ItemDatabase.LogicBlocks;
		}
		if (id == 5) {
			item = (ItemData)InventoryHandler.ItemDatabase.MementoHorseshoeMagnet;
		}
		if (item != null) {
			InventoryHandler.UpdateItem(item, 1);
		}
		return;
	}
	
	public static void GiveItemFromId(long id, bool local, long locationId) {
		// Clone the saved interaction because they're not reusable
		InteractionPickItem interaction = UnityEngine.Object.Instantiate(APPickItem,
			APScene).Cast<InteractionPickItem>();
		interaction._ItemQuantity = 1;
		if (id == 418) {
			BruisersReceived = true;
			if (!LocationFinder.StartingWeaponFound()) {
				interaction._ItemQuantity = 0;
			} // Having the bruisers before entering Z03_03 from the lower left locks you behind a door
		}
		if (id == (long)SessionTools.SlotData["starting_weapon"]) {
			UnityEngine.Object.Destroy(interaction.gameObject);
			return; // Starting weapon is always handled locally
		}
		if (local && !LocationFinder.UnscoutedLocations.Contains(locationId)) {
			UnityEngine.Object.Destroy(interaction.gameObject);
			return; // location was scouted and handled locally
		}
		interaction._ItemData = GetItemData(id, true);
		interaction.ExecutePickItem();
	}
	
	public static int FindItemCount(string variables) {
		int index = variables.IndexOf("ArchipelagoItems");
		if (index == -1)
			return 0;
		else {
			if (int.TryParse(variables.Substring(index + 17, 3), out int number))
				return number;
			else
				return 0;
		}
	}
	
	private static void log(string message) {
		Melon<Randomizer>.Logger.Msg(message);
	}
	
	public static void MakeAPInteraction() {
		APScene = SceneManager.GetSceneByName("Master");
		APPickItemGO = new GameObject("Archipelago");
		SceneManager.MoveGameObjectToScene(APPickItemGO, APScene);
		APPickItem = APPickItemGO.AddComponent<InteractionPickItem>();
		APPickItem._ShowNotification = true;
		APPickItem._ItemQuantity = 1;
		APItemData = UnityEngine.Object.Instantiate(InventoryHandler.ItemDatabase.Laptops).Cast<ItemData>();
		APItemData.VariableName = "Items.Archipelago_Item";
		APPickItem._ItemData = APItemData;
		APItemData._NameID = "Randomized Item";
		APItemData._DescriptionID = "A randomized item from Archipelago.";
	}
	
	public static Dictionary<long, int> ProgressiveItems;
	public static Dictionary<long, bool> ProgressiveThreeCopies; // true for items with three copies, false for 2
	private static bool newData;
	
	public static void FillProgressiveItems(Dictionary<long, int> loadedProgressiveItems) {
		if (loadedProgressiveItems != null) {
			newData = false;
			ProgressiveItems = loadedProgressiveItems;
		} else {
			newData = true;
			ProgressiveItems = new Dictionary<long, int>();
		}
		ProgressiveThreeCopies = new Dictionary<long, bool>();
		// addProgressiveEntry(215, false); // 3 eventually
		addProgressiveEntry(224, false); // 3 eventually
		addProgressiveEntry(233, true);
		addProgressiveEntry(236, false); // 3 eventually
		addProgressiveEntry(242, true);
		addProgressiveEntry(245, true);
		addProgressiveEntry(251, true);
		addProgressiveEntry(257, true);
		addProgressiveEntry(300, false); // 3 eventually
		// addProgressiveEntry(304, false);
		// addProgressiveEntry(316, false);
	}
	
	private static void addProgressiveEntry(long id, bool threeCopies) {
		if (newData) {
			ProgressiveItems.Add(id, 0);
		}
		ProgressiveThreeCopies.Add(id, threeCopies);
	}
	
	// public static ItemData GetItemData(long id) {
	// 	return GetItemData(id, true);
	// }
	
	public static ItemData GetItemData(long id, bool itemIsBeingGranted) {
		if (itemIsBeingGranted) {
			Quests.CheckForQuestItem(id);
			if (id == 418) {
				BruisersReceived = true;
			} else if (id == 3) {
				InventoryHandler.Money += 13;
				UpdateMoneyUI();
			} else if (id == 4) {
				InventoryHandler.Money += 26;
				UpdateMoneyUI();
			}
		}
		int ones, hundreds;
		ItemDatabase items = InventoryHandler.ItemDatabase;
		hundreds = Math.DivRem((int)id, 100, out ones);
		if (ProgressiveItems.ContainsKey(id)) {
			if (ProgressiveThreeCopies[id]) {
				ones += Math.Clamp(ProgressiveItems[id], 0, 2);
			} else {
				ones += Math.Clamp(ProgressiveItems[id], 0, 1);
			}
			if (itemIsBeingGranted) {
				ProgressiveItems[id]++;
				log("Incremented ProgressiveItems for ID " + id.ToString());
			}
		}
		switch (hundreds) {
			case 1: // Abilities
				return items.Abilities[ones];
			case 2: // Biomorphs
				BiomorphRewardData reward = Biomorphs.GetBiomorphRewardData(ones);
				if (itemIsBeingGranted) {
					Biomorphs.CheckForSmallerAttack(ones);
					Biomorphs.Apply(reward);
					DialogueLua.SetVariable("Archipelago_Biomorphs_" + ones.ToString("D2"), true);
				}
				return reward.ItemData;
			case 3: // Blueprints
				return items.Blueprints[ones].Cast<ItemData>();
			case 4: // Chips
				return items.Chips[ones];
			case 5: // Mementos
				return items.Mementos[ones];
			case 6: // Scargatos
				if (itemIsBeingGranted) {
					ScargatoCount++;
				}
				return items.Scargatos[ones];
			case 7: // Will Discs
				return items.WillDiscs[ones].Cast<ItemData>();
			case 8: // Other key items
				return items.KeyItems[ones];
			case 0: // Other
				if (ones == 1) {
					return items.Laptops.Cast<ItemData>();
				} else if (ones == 2) {
					return items.MementoSocket;
				} else if (ones == 3 || ones == 4) {
					ItemData item = UnityEngine.Object.Instantiate(InventoryHandler.ItemDatabase.Money);
					item.VariableName = "Items.Archipelago_Money_Item";
					if (ones == 3) {
						item._NameID = "13 Plaques";
					} else {
						item._NameID = "26 Plaques";
					}
					return item;
				} else {
					return null;
				}
			default:
				return null;
		}
	}
	
	// abilityName should have no spaces, like in the save data variable name
	// step one: ensure you have the ability if the capsule has been checked,
	// and don't have the ability if it hasn't
	// step two: ensure you have the ability if you've received it,
	// and don't have the ability if you haven't received it
	// Call step one before loading the capsule, and step two afterward
	public static void LoadCapsuleCorrectly(AbilityData ability, string abilityName, bool stepOne) {
		if (stepOne) {
			string locationVariable = "Archipelago_Ability_" + abilityName + "_Location";
			if (DialogueLua.GetVariable(locationVariable, false)) {
				InventoryHandler.UpdateItem(ability, 1, false);
			} else {
				InventoryHandler.UpdateItem(ability, 0, false);
			}
		} else {
			string itemVariable = "Archipelago_Ability_" + abilityName + "_Item";
			if (DialogueLua.GetVariable(itemVariable, false)) {
				InventoryHandler.UpdateItem(ability, 1, false);
			} else {
				InventoryHandler.UpdateItem(ability, 0, false);
			}
		}
	}
	
	public static void UpdateMoneyUI() {
		UserInterfaceHandler.HUDScreen._MoneyUI.GetComponent<HUDMoneyUI>().OnMoneyUpdated(0);
	}
}

public enum Chips {
	FerroxField = 0,
	CalamityBringer = 3,
	ScargatoWrath = 6,
	Executioner = 9,
	ShadowSting = 12,
	PainLegion = 15,
	Bruisers = 18,
	BarbDrizzle = 21,
	ForsakenEater = 24,
	PhoenixBlow = 27,
	LittleHelper = 30,
	FerroxSpecter = 33,
	FerroxRoar = 36,
	MechaCrash = 39,
	FerroxHurricane = 42
};