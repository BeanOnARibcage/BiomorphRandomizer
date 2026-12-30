using UnityEngine;
using Il2CppTMPro;
using Il2CppLDS.MindBreaker.UI;
using Il2CppPixelCrushers;
using UnityEngine.UI;

namespace BiomorphRandomizer;

public static class Menu {
	public static GameObject APButtonGO;
	public static GameObject APMenuPanel;
	private static TextTable textTable;
	private static List<TMP_InputField> connectionInfo;
	
	public static void MakeMenu() {
		connectionInfo = new List<TMP_InputField>();
		GameObject startGame =
			GameObject.Find("UI Manager/Title Screen/Canvas/Title Panel/Panel_Pivot/Start Game Button");
		if (startGame == null) {
			notFound("Start Game button");
			return;
		}
		APButtonGO = UnityEngine.Object.Instantiate(startGame, startGame.transform.parent).Cast<GameObject>();
		APButtonGO.name = "Archipelago Button";
		APButtonGO.transform.SetSiblingIndex(1);
		Transform textTransform = APButtonGO.transform.Find("Panel_Pivot/Menu Socket Image/Title Text");
		if (textTransform == null) {
			notFound("Button text");
			return;
		}
		LocalizeUI text = textTransform.gameObject.GetComponent<LocalizeUI>();
		textTable = text.textTable;
		updateTextTable();
		text.fieldName = "AP_Archipelago";
		Transform dummyTextTransform = textTransform.parent.parent.Find("Menu Socket Glow/Dummytextforscaling");
		if (dummyTextTransform == null) {
			notFound("Dummy text");
			return;
		}
		LocalizeUI dummyText = dummyTextTransform.gameObject.GetComponent<LocalizeUI>();
		dummyText.fieldName = "AP_Archipelago";
		Transform panelsParent = APButtonGO.transform.parent.parent.parent;
		Transform optionsGameTransform = panelsParent.Find("Options Game Panel");
		if (optionsGameTransform == null) {
			notFound("Options Game Panel");
			return;
		}
		APMenuPanel = UnityEngine.Object.Instantiate(optionsGameTransform.gameObject,
			panelsParent).Cast<GameObject>();
		APMenuPanel.name = "Archipelago Panel";
		APButtonGO.GetComponent<PanelSwitcherUI>()._PanelToOpen = APMenuPanel;
		setUpPanel();
	}
	
	private static void setUpPanel() {
		APMenuPanel.GetComponent<MenuSubButtonHandler>()._PanelToOpen = 
			APMenuPanel.transform.parent.Find("Title Panel").gameObject;
		Transform panelPivot = APMenuPanel.transform.GetChild(0);
		Transform title = panelPivot.Find("Header Image/Options Text");
		if (title == null) {
			notFound("Panel title text");
			return;
		}
		title.gameObject.GetComponent<LocalizeUI>().fieldName = "AP_Archipelago";
		Transform enter = panelPivot.Find("Prefab_ButtonControllerActionBar/" +
			"Prefab_ButtonControllerAction_Apply/Action Text");
		if (enter == null) {
			notFound("Apply button text");
			return;
		}
		enter.gameObject.GetComponent<ControllerButtonActionUI>()._FieldName = "AP_Edit";
		enter.parent.gameObject.SetActive(true);
		
		RectTransform rt;
		Vector2 d; // displacement
		
		Transform host = panelPivot.Find("Prefab_Options_Header_Language/Options Text");
		if (host == null) {
			notFound("Language header text");
			return;
		}		
		host.gameObject.GetComponent<LocalizeUI>().fieldName = "AP_Host";
		Transform hostInputTransform = panelPivot.Find("Prefab_Options_Button_Language/Button");
		if (hostInputTransform == null) {
			notFound("Language button");
			return;
		}
		GameObject hostInput = hostInputTransform.gameObject;
		UnityEngine.Object.DestroyImmediate(hostInput.GetComponent<Button>());
		UnityEngine.Object.Destroy(hostInput.GetComponent<SettingsLanguageUI>());
		TMP_InputField hostInputField = hostInput.AddComponent<TMP_InputField>();
		connectionInfo.Add(hostInputField);
		hostInputField.shouldActivateOnSelect = false;
		hostInputField.transition = Selectable.Transition.None;
		Transform hostText = hostInputTransform.Find("Options Text");
		if (hostText == null) {
			notFound("Language button text");
			return;
		}
		hostInputField.textComponent = hostText.gameObject.GetComponent<TextMeshProUGUI>();
		hostInputField.text = Preferences.Host.Value;
		d = new Vector2(0, 210);
		rt = host.parent.Cast<RectTransform>();
		rt.offsetMax += d;
		rt.offsetMin += d;
		rt = hostInputTransform.parent.Cast<RectTransform>();
		rt.offsetMax += d;
		rt.offsetMin += d;
		
		Transform port = panelPivot.Find("Prefab_Options_Header_Vibration/Options Text");
		if (port == null) {
			notFound("Vibration header text");
			return;
		}
		port.gameObject.GetComponent<LocalizeUI>().fieldName = "AP_Port";
		Transform portInputTransform = panelPivot.Find("Prefab_Options_Button_Vibration/Button");
		if (portInputTransform == null) {
			notFound("Vibration button");
			return;
		}
		GameObject portInput = portInputTransform.gameObject;
		UnityEngine.Object.DestroyImmediate(portInput.GetComponent<Button>());
		UnityEngine.Object.Destroy(portInput.GetComponent<SettingsControllerVibrationUI>());
		TMP_InputField portInputField = portInput.AddComponent<TMP_InputField>();
		connectionInfo.Add(portInputField);
		portInputField.shouldActivateOnSelect = false;
		portInputField.transition = Selectable.Transition.None;
		Transform portText = portInputTransform.Find("Options Text");
		if (portText == null) {
			notFound("Vibration button text");
			return;
		}
		portInputField.textComponent = portText.gameObject.GetComponent<TextMeshProUGUI>();
		if (Preferences.HidePort.Value) {
			portInputField.contentType = TMP_InputField.ContentType.Pin;
		} else {
			portInputField.contentType = TMP_InputField.ContentType.IntegerNumber;
		}
		portInputField.text = Preferences.Port.Value.ToString();
		d = new Vector2(0, 220);
		rt = port.parent.Cast<RectTransform>();
		rt.offsetMax += d;
		rt.offsetMin += d;
		rt = portInputTransform.parent.Cast<RectTransform>();
		rt.offsetMax += d;
		rt.offsetMin += d;
		
		Transform password = panelPivot.Find("MiniMap/Prefab_Options_Header_Minimap/Options Text");
		if (password == null) {
			notFound("Minimap header text");
			return;
		}
		password.gameObject.GetComponent<LocalizeUI>().fieldName = "AP_Password";
		Transform passwordInputTransform = password.parent.parent.Find("Prefab_Options_Button_Minimap/Button");
		if (passwordInputTransform == null) {
			notFound("Minimap button");
			return;
		}
		GameObject passwordInput = passwordInputTransform.gameObject;
		UnityEngine.Object.DestroyImmediate(passwordInput.GetComponent<Button>());
		UnityEngine.Object.Destroy(passwordInput.GetComponent<ButtonMinimapUI>());
		TMP_InputField passwordInputField = passwordInput.AddComponent<TMP_InputField>();
		connectionInfo.Add(passwordInputField);
		passwordInputField.shouldActivateOnSelect = false;
		passwordInputField.transition = Selectable.Transition.None;
		Transform passwordText = passwordInputTransform.Find("Options Text");
		if (passwordText == null) {
			notFound("Minimap button text");
			return;
		}
		passwordInputField.textComponent = passwordText.gameObject.GetComponent<TextMeshProUGUI>();
		passwordInputField.contentType = TMP_InputField.ContentType.Password;
		passwordInputField.text = Preferences.Password.Value;
		d = new Vector2(0, 230);
		rt = password.parent.parent.Cast<RectTransform>();
		rt.offsetMax += d;
		rt.offsetMin += d;
		ManageCursors(passwordInputField, false);
		
		Transform name = panelPivot.Find("CameraShake/Prefab_Options_Header_CameraShake/Options Text");
		if (name == null) {
			notFound("Camera Shake header text");
			return;
		}
		name.gameObject.GetComponent<LocalizeUI>().fieldName = "AP_Name";
		Transform nameInputTransform = name.parent.parent.Find("Prefab_Options_Button_CameraShake/Button");
		if (nameInputTransform == null) {
			notFound("Camera Shake button");
			return;
		}
		GameObject nameInput = nameInputTransform.gameObject;
		UnityEngine.Object.DestroyImmediate(nameInput.GetComponent<Button>());
		UnityEngine.Object.Destroy(nameInput.GetComponent<ButtonCameraShakeUI>());
		TMP_InputField nameInputField = nameInput.AddComponent<TMP_InputField>();
		connectionInfo.Add(nameInputField);
		nameInputField.shouldActivateOnSelect = false;
		nameInputField.transition = Selectable.Transition.None;
		Transform nameText = nameInputTransform.Find("Options Text");
		if (nameText == null) {
			notFound("Camera Shake button text");
			return;
		}
		nameInputField.textComponent = nameText.gameObject.GetComponent<TextMeshProUGUI>();
		nameInputField.text = Preferences.Slotname.Value;
		d = new Vector2(0, 240);
		rt = name.parent.parent.Cast<RectTransform>();
		rt.offsetMax += d;
		rt.offsetMin += d;
		ManageCursors(nameInputField, false);
		
		Transform startGame = UnityEngine.Object.Instantiate(
			APButtonGO.transform.parent.GetChild(0), panelPivot).Cast<Transform>();
		startGame.gameObject.name = "Start Game Button";
		startGame.gameObject.GetComponent<PanelSwitcherUI>()._PanelToClose = APMenuPanel;
		rt = startGame.Cast<RectTransform>();
		rt.anchorMax = new Vector2(0.5f, 0.5f);
		rt.anchorMin = new Vector2(0.5f, 0.5f);
		rt.offsetMax = new Vector2(50, -500);
		rt.offsetMin = new Vector2(-50, -500);
		
		Button startGameButton = startGame.gameObject.GetComponent<Button>();		
		hostInputField.navigation = connectSelectable(portInputField, startGameButton);
		portInputField.navigation = connectSelectable(passwordInputField, hostInputField);
		passwordInputField.navigation = connectSelectable(nameInputField, portInputField);
		nameInputField.navigation = connectSelectable(startGameButton, passwordInputField);
		startGameButton.navigation = connectSelectable(hostInputField, nameInputField);
	}
	
	private static void updateTextTable() {
		textTable.AddField("AP_Archipelago");
		textTable.SetFieldTextForLanguage("AP_Archipelago", 0, "Archipelago");
		textTable.AddField("AP_Edit");
		textTable.SetFieldTextForLanguage("AP_Edit", 0, "Edit/Confirm");
		// textTable.AddField("AP_Confirm");
		// textTable.SetFieldTextForLanguage("AP_Confirm", 0, "Confirm");
		textTable.AddField("AP_Host");
		textTable.SetFieldTextForLanguage("AP_Host", 0, "Host");
		textTable.AddField("AP_Port");
		textTable.SetFieldTextForLanguage("AP_Port", 0, "Port");
		textTable.AddField("AP_Password");
		textTable.SetFieldTextForLanguage("AP_Password", 0, "Password");
		textTable.AddField("AP_Name");
		textTable.SetFieldTextForLanguage("AP_Name", 0, "Player Name");
	}
	
	public static void ManageCursors(TMP_InputField input, bool activate) {
		if (APMenuPanel == null) {
			return;
		}
		if (! input.gameObject.transform.IsChildOf(APMenuPanel.transform)) {
			return;
		}
		Transform cursors = input.gameObject.transform.parent.Find("Cursors");
		if (cursors == null) {
			notFound("Input field's cursors");
			return;
		}
		cursors.gameObject.SetActive(activate);
	}
	
	private static Navigation connectSelectable(Selectable down, Selectable up) {
		Navigation n = Navigation.defaultNavigation;
		n.mode = Navigation.Mode.Explicit;
		n.selectOnDown = down;
		n.selectOnUp = up;
		return n;
	}
	
	private static void notFound(string missingThing) {
		MelonLoader.Melon<Randomizer>.Logger.Warning(missingThing + " not found");
		return;
	}
	
	public static SaveSlotUI GetSaveSlotUI(int slot) {
		if (APMenuPanel == null) {
			notFound("Archipelago Menu Panel");
			return null;
		}
		Transform saveSlot = APMenuPanel.transform.parent.Find("Game Selection Panel" +
				"/Panel_Pivot/Save Slot " + slot.ToString() + "/Game Button");
		if (saveSlot == null) {
			notFound("Save slot " + slot.ToString());
			return null;
		}
		return saveSlot.gameObject.GetComponent<SaveSlotUI>();
	}
	
	public static bool ConnectionInfoHasChanged() {
		int port;
		if (connectionInfo == null || connectionInfo.Count < 4 ||
				!int.TryParse(connectionInfo[1].text, out port)) {
			MelonLoader.Melon<Randomizer>.Logger.Warning("Invalid/uninitialized connection info; using previous");
			return false;
		}
		bool changed = false;
		changed = changed && Preferences.Host.Value != connectionInfo[0].text;
		changed = changed && Preferences.Port.Value != port;
		changed = changed && Preferences.Password.Value != connectionInfo[2].text;
		changed = changed && Preferences.Slotname.Value != connectionInfo[3].text;
		return changed;
	}
	
	public static void SaveConnectionInfo() {
		int port;
		if (connectionInfo == null || connectionInfo.Count < 4 ||
				!int.TryParse(connectionInfo[1].text, out port)) {
			MelonLoader.Melon<Randomizer>.Logger.Warning("Invalid/uninitialized connection info; using previous");
			return;
		}
		Preferences.Host.Value = connectionInfo[0].text;
		Preferences.Port.Value = port;
		Preferences.Password.Value = connectionInfo[2].text;
		Preferences.Slotname.Value = connectionInfo[3].text;
	}
}