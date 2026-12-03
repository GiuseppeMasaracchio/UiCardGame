using Godot;
using Godot.Collections;
using System.Threading.Tasks;

public partial class DataHandler : RefCounted
{
	[Export] private string decksDataPath = "user://Decks.data";
	[Export] private string settingsDataPath = "user://Settings.cfg";

	private Dictionary<string, Variant> settingsData = new Godot.Collections.Dictionary<string, Variant>
	{
		{"Fullscreen", new CheckButton()},
		{"Resolution", new OptionButton()},
		{"MasterVolume", new HSlider()},
		{"MusicVolume", new HSlider()},
		{"EffectsVolume", new HSlider()},
	};

	private Dictionary<string, int> cardData = new();

	public Dictionary<string, Variant> SerializeDeck(Deck d)
	{
		var serializedData = new Dictionary<string, Variant>();
		var cardData = new Dictionary<string, Variant>();
		int index = 0;
		foreach (Card c in d.startingCards)
		{
			cardData.Add("Name", c.GetCreaturesName());
			cardData.Add("Attack", c.body.GetAttack());
			cardData.Add("Health", c.body.GetHealth());
			cardData.Add("AbilityId", (int)c.body.GetAbilityId());
			
			serializedData.Add($"Card_{index}", cardData.Duplicate());
			index++;
			cardData.Clear();
		}
		
		return serializedData;
	}

	public void DeserializeData(Dictionary<string, Variant> data, Deck deck)
	{
		foreach (var kvp in data)
		{
			var cardData = kvp.Value.AsGodotDictionary<string, Variant>();
			GameTypes.CardInfo tempCardInfo = new()
			{
				name = cardData["Name"].AsString(),
				attack = cardData["Attack"].AsInt32(),
				health = cardData["Health"].AsInt32(),
				abilityId = cardData["AbilityId"].AsInt32()
			};

			var tempCard = Mediator.Instance.GenerateCard(tempCardInfo);
			
			tempCard.TransferTo(deck);
			tempCard.AddToGroup("P1");
			deck.cardArray.Add(tempCard);
		}

		deck.startingCards = deck.cardArray;
	}
	
	public async Task SavePlayersDeck(Deck deck)
	{
		if (deck == null || deck.cardArray == null)
		{
			GD.PrintErr("Salvataggio fallito: Deck non valido!");
			return;
		}

		var decksData = SerializeDeck(deck);
		await SaveAsBinary(decksDataPath, decksData);
	}
	public bool LoadPlayersDeck(Deck deck)
	{
		var decksData = LoadFromBinary(decksDataPath);

		if (decksData == null)
			return false;

		DeserializeData(decksData, deck);
		
		return true;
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
	

	public Dictionary<string, Variant> LoadSettingsData()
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
	private void SaveAsJson(string path, Dictionary<string, Variant> dataToSave)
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

	private Dictionary<string, Variant> LoadFromJson(string path)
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

	private Task SaveAsBinary(string path, Dictionary<string, Variant> dataToSave)
	{
		var globalPath = ProjectSettings.GlobalizePath(path); //Superfluo
		
		var file = FileAccess.Open(globalPath, FileAccess.ModeFlags.Write);
		if (file == null)
		{
			GD.PrintErr($"Salvataggio fallito: errore file {path} ", Error.CantOpen);
			return Task.CompletedTask;
		}

		if (!file.StoreVar(dataToSave))
		{
			GD.PrintErr($"Salvataggio fallito: errore file: {path} ", Error.InvalidData);
			return Task.CompletedTask;
		}
		
		file.Flush();
		file.Close();
		
		return  Task.CompletedTask;
	}

	private Dictionary<string, Variant> LoadFromBinary(string path)
	{
		var globalPath = ProjectSettings.GlobalizePath(path);
		
		if(!FileAccess.FileExists(globalPath))
		{
			GD.PrintErr($"Errore file {globalPath}: Caricamento fallito ", Error.DoesNotExist);
			return null;
		}
		var file = FileAccess.Open(globalPath, FileAccess.ModeFlags.Read);
		if (file == null)
		{
			GD.PrintErr($"Errore file {globalPath}: Caricamento fallito ", Error.CantOpen);
			return null;
		}

		var data = file.GetVar();
		if (data.VariantType != Variant.Type.Dictionary)
		{
			GD.PrintErr($"Tipo di dato non valido: {data.VariantType} ", Error.InvalidData);

			return null;
		}
		file.Flush();
		file.Close();

		return data.AsGodotDictionary<string, Variant>();
	}
	#endregion

	#region PlayerPrefs
	ConfigFile playerPrefs = new();
	private void SavePlayerPrefs(string path, Dictionary<string, Variant> dataToSave)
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
