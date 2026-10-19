using System.Security.Cryptography;
using Godot;
using Godot.Collections;

public partial class DataHandler : Node
{
	[Export] private string decksDataPath = "user://Decks.data";
	[Export] private string settingsDataPath = "user://Settings.data";
	
	
	private Dictionary<string, Variant> settingsData = new Dictionary<string, Variant>();
	private Dictionary<string, Variant> decksData = new Dictionary<string, Variant>
	{
		{ "Player1", new Deck() },
		{ "Player2", new Deck() }
	};

// Called when the node enters the scene tree for the first time.

	#region SavingData

	public void SaveSettingsDataAsJson()
	{
		SaveDataAsJSON(settingsDataPath, settingsData);
	}

	public void SaveSettingsDataAsBinary()
	{
		SaveDataAsBinary(settingsDataPath, settingsData);
	}

	public void SaveP1DeckAsBinary(Deck deck)
	{
		decksData["Player1"] = deck;
		SaveDataAsBinary(decksDataPath, decksData);
	}

	public void SaveP2DeckAsBinary(Deck deck)
	{
		decksData["Player2"] = deck;
		SaveDataAsBinary(decksDataPath, decksData);
	}

	private void SaveDataAsBinary(string path, Dictionary<string, Variant> data)
	{
		var fileToWrite = OpenFileForWrite(path);
		if (fileToWrite == null) 
			return;
		
 		fileToWrite.StoreVar(data, false);
		fileToWrite.Close();
	}
	
	private void SaveDataAsJSON(string path, Dictionary<string, Variant> data)
	{
		var fileToWrite = OpenFileForWrite(path);
		if (fileToWrite == null) 
			return;
		
		fileToWrite.StoreString(Json.Stringify(data));
		fileToWrite.Close();
	}
	#endregion

	#region LoadingData

	public void LoadSettingsFromJson()
	{
		LoadFromJson(settingsDataPath, settingsData);
	}

	public void LoadSettingsFromBinary()
	{
		LoadFromBinary(settingsDataPath, settingsData);
	}

	public void LoadDecksFromJson()
	{
		LoadFromJson(decksDataPath,  decksData);
	}

	public void LoadDecksFromBinary()
	{
		LoadFromBinary(decksDataPath, decksData);
	}

	private void LoadFromJson(string path, Dictionary<string, Variant> data)
	{
		var fileToRead = OpenFileForRead(path);
		if (fileToRead == null) 
			return;

		var json_string = fileToRead.GetAsText();
		fileToRead.Close();

		Json tempJson = new Json();
		var err = tempJson.Parse(json_string);
		if (err != Error.Ok)
		{
			GD.PushError("Error  loading Json: ", System.Enum.GetName(typeof(Error), err));
			return;
		}
		
		var jsonData = Json.ParseString(json_string);
		if (jsonData.VariantType != Variant.Type.Dictionary)
		{
			GD.PushError("Json data error: ", Error.InvalidData);
			return;
		}
		
		data.Merge(jsonData.AsGodotDictionary<string, Variant>());
	}

	private void LoadFromBinary(string path, Dictionary<string, Variant> data)
	{
		var fileToRead = OpenFileForRead(path);
		if (fileToRead == null)
			return;

		var binaryData = fileToRead.GetVar(false);
		if (binaryData.VariantType != Variant.Type.Dictionary)
		{
			GD.PushError("Json data error: ", Error.InvalidData);
			return;
		}
		
		data.Merge(binaryData.AsGodotDictionary<string, Variant>());
	}
	#endregion
	
	private Error CheckOrCreateDirectory(string directoryPath)
	{
		var path = directoryPath.GetBaseDir();
		if (DirAccess.DirExistsAbsolute(path))
			return Error.Ok;
		return DirAccess.MakeDirRecursiveAbsolute(path);
	}
	
	private FileAccess OpenFileForWrite(string path)
	{
		var err = CheckOrCreateDirectory(path);
		if (err != Error.Ok)
		{
			GD.PushError("Error: " + System.Enum.GetName(typeof(Error), err) );
			return null;
		}
		var file = FileAccess.Open(path, FileAccess.ModeFlags.Write);
		if(file == null)
			GD.Print(FileAccess.GetOpenError());
		
		return file;
	}
	
	private FileAccess OpenFileForRead(string path)
	{
		if (!FileAccess.FileExists(path))
			return null;

		var fileToRead = FileAccess.Open(path, FileAccess.ModeFlags.Read);
		if (fileToRead == null)
		{
			GD.PushError("Error reading file: ", FileAccess.GetOpenError() );
			return null;
		}
		
		return fileToRead;
	}
}
