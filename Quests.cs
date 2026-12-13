using Il2CppLDS.MindBreaker.Cinematics;
using Il2CppPixelCrushers.DialogueSystem;
using Il2CppLDS.MindBreaker.Data;
using Il2CppLDS.MindBreaker.Core;
using Il2CppLDS.Framework.AttributeModifiers;
using Il2CppLDS.Framework.Core;

namespace BiomorphRandomizer;

public static class Quests {
	// Sometimes if you skip through dialogue and get certain items at the end,
	// the game doesn't react correctly to you getting the item
	public enum FixableItem {
		None,
		VitalModule,
		MementoSocket
	};
	
	public static FixableItem ItemToFix = FixableItem.None;
	
	public static void SetItemToFix(ItemData item) {
		if (item == InventoryHandler.ItemDatabase.KeyItems[4]) {
			ItemToFix = FixableItem.VitalModule;
		} else if (item == InventoryHandler.ItemDatabase.MementoSocket) {
			ItemToFix = FixableItem.MementoSocket;
		}
	}
	
	public static void FixItem() {
		if (ItemToFix == FixableItem.VitalModule) {
			Attributes attr = GameManager.Hero.GetComponent<Attributes>();
			if (attr != null) {
				attr.OnVitalModulesUpdated();
			}
		} else if (ItemToFix == FixableItem.MementoSocket) {
			int n = 0;
			foreach (Archipelago.MultiClient.Net.Models.ItemInfo item 
					in SessionTools.Session.Items.AllItemsReceived) {
				if (item.ItemId == 2) {
					n++;
				}
			}
			DialogueLua.SetVariable("Global.MementoSocket", n+3);
		}
		ItemToFix = FixableItem.None;
	}
	
	// list of numbers in the scargatos' serialization data (which are 1-indexed)
	public static List<int> Scargatos = new List<int>(new int[] {1, 4, 5, 6, 8, 9, 10, 11, 12, 22, 30});
	
	private static bool wasVisitingMémé = false;
	// Quest variables I'm messing with:
	// Quest.SQ02_State1_Completed
	// Quest.SQ20_State1_Completed
	// Global.SAFEUpgradeUnlocked
	// Quest.SQ35_State1_Completed
	// Quest.SQ06_MetScavengerSon
	// Quest.SQ06 (integer)
	// Quest.SQ06_State1_Completed
	// Quest.MQ03_State1_Completed
	// Quest.MQ05_State1_Completed eventually probably
	public static void SetQuestVariables(string map) {
		if (wasVisitingMémé && map != "Z00_15") {
			foreach (int s in Scargatos) {
				DialogueLua.SetVariable("Items.Scargatos." + s.ToString("D2"),
					DialogueLua.GetVariable("Archipelago_Scargato" + s.ToString("D2") + "_Location", false));
			}
			wasVisitingMémé = false;
		}
		switch (map) {
			case "Z00_01":
				// Sewer cover
				DialogueLua.SetVariable("Quest.MQ04_State1_Completed",
					DialogueLua.GetVariable("Archipelago_Ability_WallJump_Item", false));
				break;
			case "Z00_02":
				// Boyd
				DialogueLua.SetVariable("Quest.SQ02_State1_Completed",
					DialogueLua.GetVariable("Archipelago_SQ02_State1_Item", false));
				// Marle Kertar
				DialogueLua.SetVariable("Quest.SQ20_State1_Completed",
					DialogueLua.GetVariable("Archipelago_SQ20_State1_Item", false));
				// City Registry Expansion
				DialogueLua.SetVariable("Quest.MQ04_State1_Completed",
					DialogueLua.GetVariable("SerializationData_FlashbackAthenaeum_03", false));
				goto case "Z03_06";
			case "Z00_15":
				// Mémé
				DialogueLua.SetVariable("Game.ScargatosFound", ItemGiver.ScargatoCount);
				foreach (int s in Scargatos) {
					DialogueLua.SetVariable("Items.Scargatos." + s.ToString("D2"),
						DialogueLua.GetVariable("Archipelago_Scargato" + s.ToString("D2") + "_Item", false));
				}
				wasVisitingMémé = true;
				return;
			case "Z04_01":
				// Boyd
				DialogueLua.SetVariable("Quest.SQ02_State1_Completed",
					DialogueLua.GetVariable("SerializationData_Z04_Quest_Wrench_01", false));
				return;
			case "Z03_06":
				// Boyd
				DialogueLua.SetVariable("Global.SAFEUpgradeUnlocked",
					DialogueLua.GetVariable("Quest.SQ02_State4_Completed", false) &&
					DialogueLua.GetVariable("Global.SAFEKits", 0) > 0);
				return;
			case "Z04_06":
				// Marle Kertar
				DialogueLua.SetVariable("Quest.SQ20_State1_Completed",
					DialogueLua.GetVariable("SerializationData_Blueprint_MarleShop_01", false));
				return;
			case "Z04_10":
				// Meed
				DialogueLua.SetVariable("Quest.SQ35_State1_Completed",
					DialogueLua.GetVariable("SerializationData_Quest_SQ35_LetterTapper_01", false));
				return;
			case "Z04_14":
				// Meed
				DialogueLua.SetVariable("Quest.SQ35_State1_Completed",
					DialogueLua.GetVariable("Archipelago_SQ35_State1_Item", false));
				return;
			case "Z01_18":
				// Busko
				DialogueLua.SetVariable("Quest.SQ06_MetScavengerSon",
					DialogueLua.GetVariable("Archipelago_SQ06_Busko_Location", false));
				return;
			case "Z00_06":
				// Skipio
				DialogueLua.SetVariable("Quest.SQ06",
					DialogueLua.GetVariable("Archipelago_SQ06_Busko_Item", false) ? 1 : 0);
					// 1 if true, 0 if false
				DialogueLua.SetVariable("Quest.SQ06_State1_Completed",
					DialogueLua.GetVariable("Archipelago_SQ06_State1_Location", false));
				return;
			case "Z01_21":
				// Salm and Alma
				DialogueLua.SetVariable("Quest.MQ03_State1_Completed",
					DialogueLua.GetVariable("SerializationData_Z01_Quest_KertarGuildRing_01", false));
				return;
			case "Z01_08":
				// Salm and Alma
				DialogueLua.SetVariable("Quest.MQ03_State1_Completed",
					DialogueLua.GetVariable("Archipelago_MQ03_State1_Item", false));
				return;
			case "Z01_10":
				// Entering the dunes from an unexpected direction
				DialogueLua.SetVariable("Quest.MQ02_State1", true);
				DialogueLua.SetVariable("Quest.MQ02_State1_Completed", true);
				return;
			case "Z02_09":
				// Wall Jump Capsule
				ItemGiver.LoadCapsuleCorrectly(InventoryHandler.ItemDatabase.Abilities[9], "WallJump", true);
				return;
		}
	}
	
	public static void CheckForQuestItem(long id) {
		if (id / 100 == 6) {
			long s = id % 100 + 1;
			DialogueLua.SetVariable("Archipelago_Scargato" + s.ToString("D2") + "_Item", true);
			return;
		}
		switch (id) {
			case 820:
				DialogueLua.SetVariable("Archipelago_SQ02_State1_Item", true);
				return;
			case 316:
				DialogueLua.SetVariable("Archipelago_SQ20_State1_Item", true);
				return;
			case 1:
				DialogueLua.SetVariable("Archipelago_SQ35_State1_Item", true);
				return;
			case 827:
				DialogueLua.SetVariable("Archipelago_SQ06_Busko_Item", true);
				return;
			case 828:
				DialogueLua.SetVariable("Archipelago_SQ06_State1_Item", true);
				return;
			case 829:
				DialogueLua.SetVariable("Archipelago_MQ03_State1_Item", true);
				return;
			case 109:
				DialogueLua.SetVariable("Archipelago_Ability_WallJump_Item", true);
				return;
		}
	}
	
	public static void CheckForQuestLocation(long id) {
		LocationFinder.RecordLocationSerializationData(id);
		/*
		switch (id) {
			case 53:
				DialogueLua.SetVariable("Archipelago_SQ35_State3_Location", true);
				return;
			case 401:
				DialogueLua.SetVariable("Archipelago_SQ02_State1_Location", true);
				return;
			case 406:
				DialogueLua.SetVariable("Archipelago_SQ20_State1_Location", true);
				return;
			case 410:
				DialogueLua.SetVariable("Archipelago_SQ35_State1_Location", true);
				return;
			case 107:
				DialogueLua.SetVariable("Archipelago_MQ03_State1_Location", true);
				return;
			case 121:
				DialogueLua.SetVariable("Archipelago_SQ06_Busko_Location", true);
				return;
			case 61:
				DialogueLua.SetVariable("Archipelago_SQ06_State1_Location", true);
				return;
			case 204:
				DialogueLua.SetVariable("Archipelago_Ability_WallJump_Location", true);
				return;
			case 308:
				DialogueLua.SetVariable("Archipelago_Scargato22_Location", true);
				return;
			case 1:
				DialogueLua.SetVariable("Archipelago_Scargato30_Location", true);
				return;
			case 2:
				DialogueLua.SetVariable("Archipelago_Scargato01_Location", true);
				return;
			case 404:
				DialogueLua.SetVariable("Archipelago_Scargato11_Location", true);
				return;
			case 415:
				DialogueLua.SetVariable("Archipelago_Scargato12_Location", true);
				return;
			case 109:
				DialogueLua.SetVariable("Archipelago_Scargato04_Location", true);
				return;
			case 112:
				DialogueLua.SetVariable("Archipelago_Scargato05_Location", true);
				return;
			case 119:
				DialogueLua.SetVariable("Archipelago_Scargato06_Location", true);
				return;
			case 206:
				DialogueLua.SetVariable("Archipelago_Scargato08_Location", true);
				return;
			case 213:
				DialogueLua.SetVariable("Archipelago_Scargato10_Location", true);
				return;
			case 221:
				DialogueLua.SetVariable("Archipelago_Scargato09_Location", true);
				return;
		}
		*/
	}
	
	// side effect: Adds the location to LocationFinder.UnscoutedLocations if necessary
	private static ItemData chooseItemData(long id) {
		if (id < 0) {
			return ItemGiver.APItemData;
		}
		ItemData itemData = LocationFinder.ItemBeingFound(id, true);
		SetItemToFix(itemData);
		return itemData;
	}
	
	// BaseDialogueCS notes:
	// use _ItemToGiveOnEnd and _SerializationDataItemToGiveOnEnd
	// Conversations:
	// All Will's conversations (presumably)
	
	public static void HandleCinematic(BaseDialogueCS cinematic) {
		if (cinematic._SerializationDataItemToGiveOnEnd != null &&
				cinematic._ItemToGiveOnEnd != null) {
			string locationData = cinematic._SerializationDataItemToGiveOnEnd.VariableName;
			long id = LocationFinder.IdFromSerializationData(locationData);
			cinematic._ItemToGiveOnEnd = chooseItemData(id);
			SessionTools.SendLocation(id);
		}
	}
	
	// BoydCS notes
	// has properties _SerializationDataStateNCompleted where N is 0 through 5
	// Corresponding variable names are Quest.SQ02_StateN_Completed
	// State 0 Completed is true after the initial conversation with Boyd
	// State 1 Completed is true after taking the wrench from the arena chest
	// State 2 Completed is true after returning the wrench (and getting the blueprints)
	// State 3 Completed is true after building the tracking center
	// State 4 Completed is true after getting the SAFE kit
	// For the last stage, we're using Z00SQ02CS instead (same property name system)
	// State 5 Completed is true after upgrading the SAFE and getting the executioner
	
	public static void HandleCinematic(BoydCS cinematic) {
		if (DialogueLua.GetVariable(cinematic._SerializationDataState0Completed.VariableName, false) &&
			DialogueLua.GetVariable(cinematic._SerializationDataState1Completed.VariableName, false)) {
			long id = -1;
			string completed2 = cinematic._SerializationDataState2Completed.VariableName;
			if (!DialogueLua.GetVariable(completed2, false)) {
				// DialogueLua.SetVariable("Archipelago_SQ02_State2_Location", true);
				id = LocationFinder.IdFromSerializationData(completed2);
				cinematic._BlueprintBoyd = chooseItemData(id);
			} else if (DialogueLua.GetVariable(cinematic._SerializationDataState3Completed.VariableName, false)) {
				string completed4 = cinematic._SerializationDataState4Completed.VariableName;
				if (!DialogueLua.GetVariable(completed4, false)) {
					id = LocationFinder.IdFromSerializationData(completed4);
					cinematic._ItemDataSAFEUpgrade = chooseItemData(id);
				}
			}				
			if (id > 0) {
				SessionTools.SendLocation(id);
			}
		}
		return;
	}
	
	public static void HandleCinematic(Z00SQ02CS cinematic) {
		string completed5 = cinematic._SerializationDataState5Completed.VariableName;
		if (!DialogueLua.GetVariable(completed5, false)) {
			long id = LocationFinder.IdFromSerializationData(completed5);
			cinematic._ItemDataChip = chooseItemData(id);
			if (id > 0) {
				SessionTools.SendLocation(id);
			}
		}
		return;
	}
	
	// Z04SQ35CS notes
	// Quest.SQ35_...
	// State 1 Completed is (presumably) when you get the letter-tapper
	// BUT Meed in the skyway checks Items.SQ10_Laptops instead
	// State 2 Completed is when you show it to Meed in the Skyway
	// State 3 Completed is when you get the blueprint in Blightmoor
	// swap to Z00SQ10CS
	// State 4 Completed is when you build the lab
	// State 5 Completed is when you talk to Meed in the lab
	
	public static void HandleCinematic(Z04SQ35CS cinematic) {
		if (DialogueLua.GetVariable("Quest.SQ35_State2_Completed", false) &&
				!DialogueLua.GetVariable("Quest.SQ35_State3_Completed", false)) {
			long id = LocationFinder.IdFromSerializationData("Quest.SQ35_State3_Completed");
			cinematic._BlueprintLab = chooseItemData(id);
			SessionTools.SendLocation(id);
		}
	}
	
	// Z00SQ20CS notes
	// Quest.SQ20_...
	// State 1 Completed is (presumably) when you get the blueprint
	// State 2 Completed is when you build the restorer's shop
	// State 3 Completed is when Marle thanks you and gives you the chip imprinter blueprint
	// State 4 Completed is when you build the chip imprinter
	// swap to Z00RobotCS
	// State 5 Completed is when you talk to the chip imprinter
	
	public static void HandleCinematic(Z00SQ20CS cinematic) {
		if (DialogueLua.GetVariable("Quest.SQ20_State2_Completed", false) &&
			!DialogueLua.GetVariable("Quest.SQ20_State3_Completed", false)) {
			long id = LocationFinder.IdFromSerializationData("Quest.SQ20_State3_Completed");
			cinematic._BlueprintChip = chooseItemData(id);
			SessionTools.SendLocation(id);
		}
	}
	
	// Z01MQ03CS notes
	// Quest.MQ03_...
	// Quest.MQ03_SpokenOnce is when you first talk to Salm
	// State 1 Completed is when you take the ring
	// State 2 Completed is when you give it to Salm and he leaves for Blightmoor
	// 	(also starts SQ01)
	
	public static void HandleCinematic(Z01MQ03CS cinematic) {
		if (DialogueLua.GetVariable("Quest.MQ03_SpokenOnce", false) &&
			DialogueLua.GetVariable("Quest.MQ03_State1_Completed", false) &&
			!DialogueLua.GetVariable("Quest.MQ03_State2_Completed", false)) {
			long id = LocationFinder.IdFromSerializationData("Quest.MQ03_State2_Completed");
			cinematic._ItemDataAccessKey = chooseItemData(id);
			SessionTools.SendLocation(id);
		}
	}
	
	// SalmKertarCS notes
	// Quest.SQ01_...
	// State 1 Completed is when you get the blueprint from Salm
	// State 2 Completed is when you build the shop
	// State 3 Completed is when you talk to Salm at the shop
	
	public static void HandleCinematic(SalmKertarCS cinematic) {
		if (!DialogueLua.GetVariable("Quest.SQ01_State1_Completed", false)) {
			long id = LocationFinder.IdFromSerializationData("Quest.SQ01_State1_Completed");
			cinematic._ItemDataBlueprintSalm = chooseItemData(id);
			SessionTools.SendLocation(id);
		}
	}
	
	// FlashbackAthenaeumCSAfter notes
	// _ItemDataMapKey is the field to replace
	// Quest.MQ05_State1_Completed is probably the variable that corresponds to the map key
	// It also sets MQ04 state 1 completed
	// and starts MQs 6, 7, 8, and 9
	
	// Z00SQ21CS / Z00AdonCS notes
	// Quest starts when Quest.MQ04_State1_Completed is true
	// Quest.SQ21_TalkedAboutQuest is when Qodu asks you to go get Adon
	// Quest.SQ21_State1_Completed is when Adon gives you the city registry blueprint
	// Quest.SQ21_State2_Completed is when you build the city registry extension
	// Quest.SQ21_State3_Completed is when you get the community space blueprint from Qodu
	
	// Z04MQ05CS notes
	// Quest.MQ05_SpokenOnce is when you first try to get past Kohnve
	// Quest.MQ05_State1_Completed is when you get the map key at the Athenaeum
	// Quest.MQ05_State2_Completed is when you present the map key and Kohnve opens the gate
	// it checks state1 completed when deciding whether Kohnve lets you through (like normal)
	
	// Z00SewerDrillerCS notes
	// First raw materials; other two are memento socket and letter tapper (not sure of the order yet)
	// Each one has a serialization data field and an item data field
	// MementoSocket and MementoSocketNumber are the same serialization data
	
	// Pay It Forward notes
	// Z01SQ06CS
	// Quest.SQ06 = 1 and MetScavengerSon are when you get the locking mechanism from Busko
	// (Busko checks MetScavengerSon and Skipio checks Quest.SQ06)
	// Z00SQ06CS
	// State 1 Completed is when you get the letter from Skipio
	//
	// State 5 Completed is when you pick up the vase from Mezzo Skyway
	//
	// Levi is Z05SQ06CS, talking to him might be state 8 completed
	
	public static void HandleCinematic(Z01SQ06CS cinematic) {
		if (!DialogueLua.GetVariable("Quest.SQ06_MetScavengerSon", false)) {
			long id = LocationFinder.IdFromSerializationData("Archipelago_SQ06_Busko_Location");
			cinematic._ItemHalfLocket = chooseItemData(id);
			SessionTools.SendLocation(id);
		}
	}
	
	public static void HandleCinematic(Z00SQ06CS cinematic) {
		if (DialogueLua.GetVariable("Quest.SQ06", 0) > 0 &&
			!DialogueLua.GetVariable("Quest.SQ06_State1_Completed", false)) {
			long id = LocationFinder.IdFromSerializationData("Archipelago_SQ06_State1_Location");
			cinematic._ItemDataLetter = chooseItemData(id);
			SessionTools.SendLocation(id);
		}
	}
	
	
	// Miscellaneous notes
	// Z05SQ28CS is Maurice wanting the charging cables to take you between the badlands
	// and the gloomy burrows
	// State 1 completed is when you pick up the cables, and
	// State 2 completed is when you deliver them, probably
	//
	// Turning on the pump in the badlands is Quest.SQ07_State1_Completed
}