using Il2CppPixelCrushers.DialogueSystem;
using UnityEngine;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using System.Collections.Generic;
using Il2CppLDS.MindBreaker.Data;
using Il2CppLDS.MindBreaker.Core;
using Il2CppLDS.Framework.Actors;
using Il2CppInterop.Runtime;
using MelonLoader;
using Il2CppInterop.Runtime.Attributes;

namespace BiomorphRandomizer;

public static class Biomorphs {
	private static Dictionary<string, string> currentFreeBiomorphs;
	// key = monster name; value = serialization data of free biomorph
	public static Dictionary<string, int> rewardsIndexByName;
	
	public static void SetAndFillBiomorphRewards() {
		rewardsIndexByName = new Dictionary<string, int>();
		string monsterName;
		int arsenalIndex = 0;
		
		foreach (MonsterData monster in InventoryHandler.ItemDatabase.BiomorphArsenal) {
			monsterName = monster._TextTable.GetFieldTextForLanguage(monster._NameID, 1);
			rewardsIndexByName.Add(monsterName, arsenalIndex);
			arsenalIndex += 3;
		}
	}
	
	public static void SetUpBiomorphLocations() {
	}
	
	public static void ShuffleFreeBiomorphs(string room) {
		// not shuffle as in randomization, just moving them out of the way
		switch (room) {
			case "Z04_20":
				shuffleFreeBiomorph("Fubirang", "SerializationData_MindBreak_Harpoon_15",
					"SerializationData_MindBreak_Harpoon_13");
				break;
			case "Z04_19":
				shuffleFreeBiomorph("Fubirang", "SerializationData_MindBreak_Harpoon_13",
					"SerializationData_MindBreak_Harpoon_15");
				break;
			case "Z04_21":
				shuffleFreeBiomorph("Scarbyttle", "SerializationData_MindBreak_Spiky_17",
					"SerializationData_MindBreak_Spiky_14");
				break;
			case "Z04_18":
				shuffleFreeBiomorph("Scarbyttle", "SerializationData_MindBreak_Spiky_14",
					"SerializationData_MindBreak_Spiky_17");
				break;
			case "Z01_23":
				shuffleFreeBiomorph("Toroth", "SerializationData_Z01_MindBreak_Toroth_08",
					"SerializationData_Z01_MindBreak_Toroth_02");
				break;
			case "Z01_06":
				shuffleFreeBiomorph("Toroth", "SerializationData_Z01_MindBreak_Toroth_02",
					"SerializationData_Z01_MindBreak_Toroth_08");
				break;
			case "Z01_22":
				shuffleFreeBiomorph("Klerek", "SerializationData_Z01_MindBreak_Telekinesis_08",
					"SerializationData_Z01_MindBreak_Telekinesis_03");
				break;
			case "Z01_15":
				shuffleFreeBiomorph("Klerek", "SerializationData_Z01_MindBreak_Telekinesis_03",
					"SerializationData_Z01_MindBreak_Telekinesis_08");
				break;
			case "Z01_19":
				shuffleFreeBiomorph("Sorios", "SerializationData_Z01_MindBreak_Sand_11",
					"SerializationData_Z01_MindBreak_Sand_08");
				break;
			case "Z01_04":
				shuffleFreeBiomorph("Sorios", "SerializationData_Z01_MindBreak_Sand_08",
					"SerializationData_Z01_MindBreak_Sand_11");
				break;
			case "Z02_15":
				shuffleFreeBiomorph("Skrasos", "SerializationData_MindBreak_Skrasos_10",
					"SerializationData_MindBreak_Skrasos_04");
				break;
			case "Z02_19":
				shuffleFreeBiomorph("Skrasos", "SerializationData_MindBreak_Skrasos_04",
					"SerializationData_MindBreak_Skrasos_10");
				break;
			case "Z02_03":
				shuffleFreeBiomorph("Spyrux", "SerializationData_MindBreak_Sphynx_06",
					"SerializationData_MindBreak_Sphynx_04");
				break;
			case "Z02_20":
				shuffleFreeBiomorph("Spyrux", "SerializationData_MindBreak_Sphynx_04",
					"SerializationData_MindBreak_Sphynx_06");
				shuffleFreeBiomorph("Roltys", "SerializationData_MindBreak_Roltys_27",
					"SerializationData_MindBreak_Roltys_02");
				break;
			case "Z02_13":
				shuffleFreeBiomorph("Roltys", "SerializationData_MindBreak_Roltys_02",
					"SerializationData_MindBreak_Roltys_27");
				break;
		}
		return;
	}
	
	private static void shuffleFreeBiomorph(string monsterName, string dataInRoom, string alternateData) {
		if (currentFreeBiomorphs[monsterName] == dataInRoom &&
			!DialogueLua.GetVariable("Archipelago_" + monsterName + "_Any", false)) {
			DialogueLua.SetVariable(dataInRoom, 0);
			DialogueLua.SetVariable(alternateData, 2);
			currentFreeBiomorphs[monsterName] = alternateData;
		}
	}
	
	public static void CreateFreeBiomorphs() {
		// read save data variables to determine which
		// free biomorphs to give
		// (shuffle free biomorphs will also be called,
		// so it doesn't matter which room we're starting in)
		currentFreeBiomorphs = new Dictionary<string, string>();
		createFreeBiomorph("Fubirang", "SerializationData_MindBreak_Harpoon_15");
		createFreeBiomorph("Scarbyttle", "SerializationData_MindBreak_Spiky_17");
		createFreeBiomorph("Toroth", "SerializationData_Z01_MindBreak_Toroth_08");
		createFreeBiomorph("Klerek", "SerializationData_Z01_MindBreak_Telekinesis_08");
		createFreeBiomorph("Sorios", "SerializationData_Z01_MindBreak_Sand_11");
		createFreeBiomorph("Skrasos", "SerializationData_MindBreak_Skrasos_04");
		createFreeBiomorph("Spyrux", "SerializationData_MindBreak_Sphynx_04");
		createFreeBiomorph("Roltys", "SerializationData_MindBreak_Roltys_27");
	}
	
	private static void createFreeBiomorph(string monsterName, string monsterSerializationData) {
		if (!DialogueLua.GetVariable("Archipelago_" + monsterName + "_Any", false)) {
			DialogueLua.SetVariable(monsterSerializationData, 2);
			currentFreeBiomorphs[monsterName] = monsterSerializationData;
		} else {
			currentFreeBiomorphs[monsterName] = "";
		}
	}
	
	public static bool ShouldApplyLoadedBiomorphRewards = false;
	
	// If both rewards are attack, only one or the other should be applied
	// private static List<int> intermediateAttackRewards = new List<int>(
	// 	new int[] {34});
	
	// Actually apparently not?? Biomorphs with two attack rewards just get crazy damage
	private static List<int> intermediateAttackRewards = new List<int>();
		
	public static void ApplyObtainedBiomorphRewards() {
		ProgressHandler.BiomorphRewardActorDataDefense.Clear();
		ProgressHandler.BiomorphRewardArsenal.Clear();
		ProgressHandler.BiomorphRewardDamageTypesAttack.Clear();
		ProgressHandler.BiomorphRewardWeaponDataCharge.Clear();
		for (int i = 0; i < InventoryHandler.ItemDatabase.BiomorphArsenal.Count * 3; i++) {
			if (DialogueLua.GetVariable("Archipelago_Biomorphs_" + i.ToString("D2"), false)) {
				if (intermediateAttackRewards.Contains(i) && DialogueLua.GetVariable(
						"Archipelago_Biomorphs_" + (i+1).ToString("D2"), false)) {
					i++;
				}
				Apply(GetBiomorphRewardData(i));
			}
		}
		ShouldApplyLoadedBiomorphRewards = false;
	}
	
	public static void RecordBiomorph(string monsterName, string monsterSerializationData) {
		if (!currentFreeBiomorphs.ContainsKey(monsterName)) {
			return; // monster is not in scope of the randomizer yet
		}
		string variable = "Archipelago_" + monsterName + "_Any";
		if (!DialogueLua.GetVariable(variable, false)) {
			DialogueLua.SetVariable(variable, true);
			if (currentFreeBiomorphs[monsterName] != monsterSerializationData
					&& currentFreeBiomorphs[monsterName] != "") {
				DialogueLua.SetVariable(currentFreeBiomorphs[monsterName], 0);
			}
			currentFreeBiomorphs[monsterName] = "";
		}
	}
	
	public static void Apply(BiomorphRewardData reward) {
		reward._RewardID = "AP_" + reward._RewardID;
		reward.Apply();
	}
	
	// Other types could also be removed, but I only need to remove attack
	public static void Remove(BiomorphRewardDataAttack reward) {
		foreach (BiomorphRewardDataAttack.ConstraintDamageType attack in reward._ConstraintsDamageType) {
			ProgressHandler.BiomorphRewardDamageTypesAttack.Remove(attack._DamageTypeID);
		}
	}
	
	public static void CheckForSmallerAttack(int receivedRewardId) {
		int i = receivedRewardId - 1;
		if (intermediateAttackRewards.Contains(i)) {
			Remove(GetBiomorphRewardData(i).Cast<BiomorphRewardDataAttack>());
		}
	}
	
	// Takes a BiomorphRewardData that the game is trying to apply and returns
	// the corresponding location id
	public static long FindBiomorphLocationId(BiomorphRewardData reward) {
		MonsterData testMonster;
		int rewardIndex;
		Dictionary<int, long> monsterNumbers = new Dictionary<int, long>();
		// key is index in BiomorphArsenal, value is ID of first location
		monsterNumbers[5] = 2000; // Fubirang
		monsterNumbers[12] = 2003; // Scarbyttle
		monsterNumbers[19] = 2006; // Toroth
		monsterNumbers[15] = 2009; // Sorios
		monsterNumbers[8] = 2012; // Klerek
		monsterNumbers[14] = 2015; // Skrasos
		monsterNumbers[17] = 2018; // Spyrux
		monsterNumbers[11] = 2021; // Roltys
		
		foreach (KeyValuePair<int, long> pair in monsterNumbers) {
			testMonster = InventoryHandler.ItemDatabase.BiomorphArsenal[pair.Key];
			rewardIndex = testRewardList(reward, testMonster);
			if (rewardIndex >= 0) {
				return pair.Value + rewardIndex;
			}
		}
		return -1;
	}
		
	private static int testRewardList(BiomorphRewardData reward, MonsterData monster) {
		for (int i = 0; i < 3; i++) {
			if (monster.BiomorphRewards[i]._BiomorphReward == reward) {
				return i;
			}
		}
		return -1;
	}
	
	public static string MonsterName(MonsterData data) {
		if (data._TextTable == null) {
			return "";
		} else {
			return data._TextTable.GetFieldTextForLanguage(data._NameID, 1);
		}
	}
	
	public static bool IsBiomorphable(string monsterName) {
		return (monsterName != "") && currentFreeBiomorphs.ContainsKey(monsterName);
		// no need to search the dictionary if I'm using "" as the default value
	}
	
	public static bool IsMonsterUnlocked(string monsterName) {
		int index = rewardsIndexByName[monsterName];
		return DialogueLua.GetVariable("Archipelago_Biomorphs_" + index.ToString("D2"), false);
	}
	
	public static IEnumerable<MonsterData> AllUnlockedMonsters() {
		foreach (MonsterData monster in InventoryHandler.ItemDatabase.BiomorphArsenal) {
			string monsterName = monster._TextTable.GetFieldTextForLanguage(monster._NameID, 1);
			if (IsMonsterUnlocked(monsterName)) {
				yield return monster;
			}
		}
	}
	
	public static BiomorphRewardData GetBiomorphRewardData(int ones) {
		int monsterIndex, levelIndex;
		monsterIndex = Math.DivRem(ones, 3, out levelIndex);
		MonsterData monster = InventoryHandler.ItemDatabase.BiomorphArsenal[monsterIndex];
		BiomorphRewardData reward = monster.BiomorphRewards[levelIndex]._BiomorphReward;
		if (levelIndex >= 1 && reward.ItemData == null) {
			BiomorphRewardData firstReward = monster.BiomorphRewards[0]._BiomorphReward;
			reward._ItemData = UnityEngine.Object.Instantiate(
				firstReward.ItemData).Cast<ItemData>();
			reward.ItemData._DescriptionID = reward.Reward + " for the " + reward.ItemData.Name + ".";
			if (levelIndex == 1) {
				reward.ItemData._NameID = firstReward.Reward + " Level 2";
			} else {
				reward.ItemData._NameID = firstReward.Reward + " Level 3";
				if (Il2CppType.TypeFromPointer(reward.ObjectClass) == 
					Il2CppType.Of<BiomorphRewardDataChip>()) {
					reward.ItemData._SpriteIcon = reward.Icon;
				}
			}
		}
		return reward;
	}
}