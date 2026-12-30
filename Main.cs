using MelonLoader;
using HarmonyLib;

namespace BiomorphRandomizer;

public class Randomizer : MelonMod {
	private int updateCounter = 0;
	
	private bool enabled = false;
	
	public override void OnInitializeMelon() {
		LoggerInstance.Msg("Randomizer Mod was loaded");
		Preferences.CreatePreferences();
		Preferences.LoadPreferences();
		if (Preferences.Enable.Value) {
			enabled = true;
		} else {
			LoggerInstance.Msg("All patches disabled.");
		}
	}
	
	public override void OnDeinitializeMelon() {
		if (patched) {
			Patcher.UndoThePatching();
		}
		if (menuPatched) {
			Patcher.UndoTheMenuPatching();
		}
	}
	
	private bool patched = false;
	private bool menuPatched = false;
	
	public override void OnUpdate() {
		if (!enabled) return;
		if (!menuPatched) {
			if (UnityEngine.Time.fixedUnscaledTime < 0) {
				return;
			} else {
				Patcher.DoTheMenuPatching();
				menuPatched = true;
			}
		}
		if (!patched) {
			if (UnityEngine.Time.fixedUnscaledTime < 0) {
				return;
			} else {
				SessionTools.CreateSession();
				Patcher.DoThePatching();
				patched = true;
				return;
			}
		}
		if (SessionTools.LocationScouts == null && SessionTools.ScoutTask != null) {
			SessionTools.ReceiveLocationScouts();
		}
		bool checkAgain = false;
		updateCounter++;
		if (updateCounter > 30) { // Checking for items every frame is probably not necessary
			bool canGetItem = ItemGiver.CanGetItem();
			if (Biomorphs.ShouldApplyLoadedBiomorphRewards && canGetItem) {
				Biomorphs.ApplyObtainedBiomorphRewards();
			} else if (Quests.ItemToFix != Quests.FixableItem.None && canGetItem) {
				Quests.FixItem();
				checkAgain = true;
			} else if (Patches.WaitingInteraction != null && canGetItem) {
				Patches.WaitingInteraction.ExecutePickItem();
				Patches.WaitingInteraction = null;
			} else if (SessionTools.CheckConnection()) {	
				checkAgain = SessionTools.CheckForAndReceiveItem();
				LocationFinder.CheckForGoal();
			} else {
				SessionTools.Reconnect();
			}
			if (!checkAgain) {
				updateCounter = 0;
			} else {
				checkAgain = false; // otherwise checks could be every frame forever
			}
		}
	}
}