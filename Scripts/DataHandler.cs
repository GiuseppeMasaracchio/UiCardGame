using Godot;

public partial class DataHandler : RefCounted
{
	[Export] private string decksDataPath = "user://Decks.data";
	[Export] private string settingsDataPath = "user://Settings.cfg";

	private Godot.Collections.Dictionary<string, Variant> settingsData = new Godot.Collections.Dictionary<string, Variant>
	{
		{"Fullscreen", new CheckButton()},
		{"Resolution", new OptionButton()},
		{"MasterVolume", new HSlider()},
		{"MusicVolume", new HSlider()},
		{"EffectsVolume", new HSlider()},
	};

	private Godot.Collections.Dictionary<string, Variant> decksData = new();
	private Godot.Collections.Dictionary<string, int> cardData = new();
	

	public void SavePlayersDeck(Deck deck)
	{
		foreach (var c in deck.cardArray)
		{
			if (c == null)
			{
				GD.PrintErr("Card null");
				return;
			}
			if (c.body == null)
			{
				GD.PrintErr("Body null");
				return;
			}

			if (c.body.currentAbility == null)
			{
				GD.PrintErr("Ability null");
				return;
			}

			cardData.Clear();
			cardData.Add("Attack", c.body.GetAttack());
			cardData.Add("Health",  c.body.GetHealth());
			cardData.Add("AbilityId", (int)c.body.currentAbility.currentAbilityInfo.id);
			decksData.Add(c.GetName(), cardData);
		}
		
		SaveAsBinary(decksDataPath, decksData);
	}

	public void SaveSettings()
	{
		SavePlayerPrefs(settingsDataPath, settingsData);
	}

	public void UpdateSetting(string settingName, Variant value)
	{
		if (!settingsData.ContainsKey("Fullscreen")
		    || !settingsData.ContainsKey("Resolution")
		    || !settingsData.ContainsKey("MasterVolume")
		    || !settingsData.ContainsKey("MusicVolume")
		    || !settingsData.ContainsKey("EffectsVolume"))
			return;

		settingsData[settingName] = value;
	}

	public Deck LoadPlayersDeck()
	{
		GameTypes.CardInfo tempCardInfo;
		Godot.Collections.Dictionary<string, int> data;
		Card tempCard;
		Deck result = new();
		
		decksData = LoadFromBinary(decksDataPath);
		if (decksData == null)
			return null;

		foreach (var kvp in decksData)
		{
			data = (Godot.Collections.Dictionary<string, int>)kvp.Value;
			
			tempCardInfo.name =  kvp.Key;
			tempCardInfo.attack = data["Attack"];
			tempCardInfo.health = data["Health"];
			tempCardInfo.abilityId = data["AbilityId"];

			tempCard = Mediator.Instance.GenerateCard(tempCardInfo);
			tempCard.TransferTo(result);
			
			result.cardArray.Add(tempCard);
		}

		return result;
	}

	public Godot.Collections.Dictionary<string, Variant> LoadSettingsData()
	{
		LoadPlayerPrefs(settingsDataPath);

		if (settingsData == null
		    || !settingsData.ContainsKey("Fullscreen")
		    || !settingsData.ContainsKey("Resolution")
		    || !settingsData.ContainsKey("MasterVolume")
		    || !settingsData.ContainsKey("MusicVolume")
		    || !settingsData.ContainsKey("EffectsVolume"))
			return null;

		return settingsData;
	}
	
	#region JSON
	private void SaveAsJson(string path, Godot.Collections.Dictionary<string, Variant> dataToSave)
	{
		if(!DirAccess.DirExistsAbsolute(path))
			DirAccess.MakeDirRecursiveAbsolute(path);
		
		var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
		if (file == null)
		{
			GD.PrintErr("Error opening file: ", FileAccess.GetOpenError());
			return;
		}
		
		file.StoreString(Json.Stringify(dataToSave));
		file.Close();
	}

	private Godot.Collections.Dictionary<string, Variant> LoadFromJson(string path)
	{
		if(!DirAccess.DirExistsAbsolute(path))
			DirAccess.MakeDirRecursiveAbsolute(path);
		
		var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
		if (file == null)
		{
			GD.PrintErr("Error opening file: ", FileAccess.GetOpenError());
			return null;
		}

		Json jsonPacket = new();
		var err = jsonPacket.Parse(file.GetAsText());
		file.Close();
		
		if (err != Error.Ok)
		{
			GD.PrintErr(System.Enum.GetName(typeof(Error), err) );
			return null;
		}

		return jsonPacket.GetData().AsGodotDictionary<string, Variant>();
	}
	#endregion

	#region Binary
	private void SaveAsBinary(string path, Godot.Collections.Dictionary<string, Variant> dataToSave)
	{
		if(!DirAccess.DirExistsAbsolute(path))
			DirAccess.MakeDirRecursiveAbsolute(path);
		
		var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
		if (file == null)
		{
			GD.PrintErr("Error opening file: ", FileAccess.GetOpenError());
			return;
		}
		
		file.StoreVar(dataToSave);
		file.Close();
	}

	private Godot.Collections.Dictionary<string, Variant> LoadFromBinary(string path)
	{
		if(!DirAccess.DirExistsAbsolute(path))
			DirAccess.MakeDirRecursiveAbsolute(path);

		var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
		if (file == null)
		{
			GD.PrintErr("Error opening file: ", FileAccess.GetOpenError());
			return null;
		}

		return file.GetVar().AsGodotDictionary<string, Variant>();
	}
	#endregion

	#region PlayerPrefs
	ConfigFile playerPrefs = new();
	private void SavePlayerPrefs(string path, Godot.Collections.Dictionary<string, Variant> dataToSave)
	{
		foreach (var kvp in dataToSave)
			playerPrefs.SetValue("PlayerPrefs",  kvp.Key,  kvp.Value);

		playerPrefs.Save(path);
	}

	private void LoadPlayerPrefs(string path)
	{
		if (playerPrefs.Load(path) != Error.Ok)
			return;
		
		foreach(var kvp in settingsData)
			settingsData[kvp.Key] = playerPrefs.GetValue("PlayerPrefs", kvp.Key);
	}
	#endregion
}
