using System.Drawing;
using Godot;

public partial class Mediator : Node2D
{
	public static Mediator Instance;
	
	private BoardReferences _boardReferences;
	
	private ScenesReferences _scenes = new();
	private AbilitiesRef _abilitiesRef = new();
	private CardSpawner _cardSpawner = new();
	private DataHandler _dataHandler = new();

	private AudioHandler _audioHandler;
	private NinePatchRect _highlightFrame;

	public override void _Ready()
	{
		Instance = this;
		
		_audioHandler = GD.Load<PackedScene>("res://Scenes/audio_handler.tscn").Instantiate<AudioHandler>();
		AddChild(_audioHandler);
		
		_highlightFrame = GD.Load<PackedScene>("res://Scenes/highlight_frame.tscn").Instantiate<NinePatchRect>();
		AddChild(_highlightFrame);
	}
	
	
	#region Buttons Methods
		public void OnCardClick(Card c)
		{
			switch (c.GetState())
			{
				case GameTypes.CardStates.inHand:
					_boardReferences.summonSystem.SetCreature(c);
					break;
				
				 case GameTypes.CardStates.onBoard:
					if(_boardReferences.summonSystem.IsSummoning())
						_boardReferences.summonSystem.SacrificeCreature(c);
					break;
			}
		}
		
		public void OnSlotClick(EmptySlot s)
		{
			_boardReferences.summonSystem.SetSlot(s);
		}

		public void OnDeckClick(Deck d)
		{
			_boardReferences._playersRef.TurnDraw(d);
		}

		public void OnPassButtonClick()
		{
			if (_boardReferences.isMultiplayer)
				_boardReferences.multiplayerMatch.PassButtonPressed();
			else
				_boardReferences.matchSystem.PassButtonPressed();
		}

		public void OnAbilityIconClick(GameTypes.AbilityInfo ab, Card owner)
		{
			if (_boardReferences.isMultiplayer
			    && _boardReferences.multiplayerMatch.activePlayer != 1)
				return;

			if (!_boardReferences.isMultiplayer 
			    && _boardReferences.matchSystem.activePlayer != 1)
				return;
			
			if(ActivateAbility(ab,  owner))
				_boardReferences._playersRef.manabar.SpendMana(ab.manaCost);
		}

		public void OnAbilityHovered(Card owner, string abilityDescription)
		{
			 _boardReferences._abilityDetailsLabel.ShowDescription(owner,  abilityDescription);
		}

		public void OnAbilityUnhovered()
		{
			_boardReferences._abilityDetailsLabel.HideDescription();
		}
	#endregion
	
	public Card GenerateCard(GameTypes.CardInfo cardToGenerate)
	{
		return _cardSpawner.GenerateCard(cardToGenerate);
	}

	public void GetTutorialDeck(Deck d)
	{
		_cardSpawner.GenerateTutorialsDeck(d);
	}
	
	public AbilityButton GetAbilityButton(GameTypes.AbilityID id)
	{
		return _abilitiesRef.GetAbilityButton(id);
	}

	public GameTypes.AbilityInfo GetAbilityInfo(GameTypes.AbilityID id)
	{
		return _abilitiesRef.allAbliities[(int)id];
	}
	
	private bool ActivateAbility(GameTypes.AbilityInfo ability, Card owner)
	{
		if (!_boardReferences.matchSystem.hasPlayerDrawn) 
			return false;
		if (owner == null) 
			return false;
		if (owner.GetState() == GameTypes.CardStates.inHand) 
			return false;
		
		if (_boardReferences._playersRef.manabar.currentMana < ability.manaCost)
		{
			_boardReferences._communicationLabel.NewHint("Not enough mana");
			return false;
		}

		ability.Activate(owner, _boardReferences._playersRef, _boardReferences._opponentsRefs);
		return true;
	}

	public void StartHighlighting(Control node)
	{
		_highlightFrame.SetPosition(Vector2.Zero);
		_highlightFrame.Reparent(node, false);
		
		_highlightFrame.SetSize(node.Size);
		_highlightFrame.SetVisible(true);
	}

	public void StopHighlighting()
	{
		_highlightFrame.SetVisible(false);
		_highlightFrame.Reparent(this);
	}
	
	public void NewScene(GameTypes.ScenesID newId)
	{
		_scenes.ChangeScene(newId);
	}

	public void SetMultiplayerScene(Deck playersDeck, Deck opponentsDeck)
	{
		_scenes.SetMultiplayerMatch(playersDeck, opponentsDeck);
	}

	public void SetBoardRefrences(BoardReferences boardRef)
	{
		_boardReferences = boardRef;
	}

	public async void EndMatch(string winner)
	{
		if (_boardReferences.isMultiplayer)
			_boardReferences.multiplayerMatch.End(winner);
		else
			await _boardReferences.matchSystem.End(winner);
	}

	public Godot.Collections.Dictionary<string, Variant> LoadSettingsData()
	{
		return _dataHandler.LoadSettingsData();
	}

	public void UpdateSetting(string settingName, Variant dataToSave)
	{
		_dataHandler.UpdateSetting(settingName, dataToSave);
	}

	public void SaveSettingsData()
	{
		_dataHandler.SaveSettings();
	}

	public async System.Threading.Tasks.Task SavePlayerDeck(Deck deck)
	{ 
		await _dataHandler.SavePlayersDeck(deck);
	}
	
	public bool LoadPlayerDeck(Deck deck)
	{
		return _dataHandler.LoadPlayersDeck(deck);
	}

	public string SerializeDeckAsJson(Deck deck)
	{
		return Json.Stringify(_dataHandler.SerializeDeck(deck) );
	}

	public void DeserializeDeckFromJson(string data, Deck deck)
	{
		Json jsonData = new();
		jsonData.Parse(data);

		var decksData = jsonData.GetData().AsGodotDictionary<string, Variant>();
		
		_dataHandler.DeserializeData(decksData, deck);
	}
	
	public void Debug(Deck deck)
	{
		_cardSpawner.Debug(deck);
	}

	public void CheckForFusions()
	{
		_boardReferences._playersRef.slotsContainer.CheckForFusions();
	}

	public void SetSlotForFusion(EmptySlot slot)
	{
		_boardReferences.summonSystem.slotForFusion = slot;
	}
	

	public void StopHighlightingSlotForFusion()
	{
		_boardReferences._playersRef.HideFusions();
		_boardReferences.summonSystem.StopHighlightingSlotForFusion();
	}

	public void OnFusionsDeckClick()
	{
		_boardReferences._playersRef.ShowFusions();
		_boardReferences.summonSystem.StartHighlitingSlotForFusion();
	}

	public void OnFusionClick(Card fusion)
	{
		_boardReferences.summonSystem.SetFusion(fusion);	
	}

	public void StartSoundClip(GameTypes.AudioID audioId)
	{
		_audioHandler.StartSoundClip(audioId);
	}
}
