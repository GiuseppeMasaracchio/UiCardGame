using Godot;

public partial class DeckBuilder : Control
{
    [Export] private Card _giantCard, _deckEntryPreview;
    [Export] private LineEdit _nameEdit;
    [Export] private Button _addButton, _exitButton;
    [Export] private VBoxContainer _deckPreviewContainer;
    [ExportGroup("BodyButtons")] 
    [Export] private Button attackBuff, attackNerf, healthBuff, healthNerf;

    [ExportGroup("AbilityButtons")] 
    [Export] private Button _previousAbilityButton, _nextAbilityButton;
    [Export] private AbilityButton _displayAbility;
    [Export] private Label _description;

    private PackedScene _entryScene = GD.Load<PackedScene>("res://Scenes/DeckBuilder/creature_preview.tscn");
    
    public Deck resultDeck = new();
    
    private GameTypes.CardInfo cardToGenerate;

    private int sacrifices => (cardToGenerate.attack + cardToGenerate.health + _displayAbility.currentAbilityInfo.minSacrifices) - 1;
    
    
    
    public override void _Ready()
    {
        InitDeckPreview();
        InitButtons();
        ResetGiantCard();
    }

    private void InitButtons()
    {
        //Attack buttons
        attackBuff.Pressed += OnAttackBuffButtonPressed;
        attackNerf.Pressed += OnAttackNerfButtonPressed;

        //Health buttons
        healthBuff.Pressed += OnHealthBuffButtonPressed;
        healthNerf.Pressed += OnHealthNerfButtonPressed;

        //Name edit
        _nameEdit.TextChanged += (newText) =>
        {
            cardToGenerate.name =  newText;
            _giantCard.body.SetName(newText);
        };

        //Ability buttons
        _previousAbilityButton.Pressed += OnPreviusAbilityButtonPressed;
        _nextAbilityButton.Pressed += OnNextAbilityAbilityButtonPressed;

        _addButton.Pressed += OnAddButtonPressed;
        _exitButton.Pressed += OnExitButtonPress;
    }

    #region ButtonsMethods
    private void OnAttackBuffButtonPressed()
    {
        if (cardToGenerate.attack + cardToGenerate.health - 1 > 3) return;
        cardToGenerate.attack++;
        
        _giantCard.body.SetStats(cardToGenerate.attack,  _giantCard.body.GetHealth());
    }
    private void OnAttackNerfButtonPressed()
    {
        if (cardToGenerate.attack == 0) return;
        cardToGenerate.attack--;
        
        _giantCard.body.SetStats(cardToGenerate.attack,  _giantCard.body.GetHealth());
    }

    private void OnHealthBuffButtonPressed()
    {
        if (cardToGenerate.attack + cardToGenerate.health - 1 > 3) return;
        cardToGenerate.health++;
        
        _giantCard.body.SetStats(_giantCard.body.GetAttack(),  cardToGenerate.health);
    }

    private void OnHealthNerfButtonPressed()
    {
        if (cardToGenerate.health == 1) return;
        cardToGenerate.health--;

        _giantCard.body.SetStats(_giantCard.body.GetAttack(),  cardToGenerate.health);
    }

    private void OnPreviusAbilityButtonPressed()
    {
        if ((GameTypes.AbilityID)cardToGenerate.abilityId == GameTypes.AbilityID.nothing)
            cardToGenerate.abilityId = (int)GameTypes.AbilityID.drawCreature;
        else cardToGenerate.abilityId--;
        
        UpdateAbilityPreview();
    }

    private void OnNextAbilityAbilityButtonPressed()
    {
        if((GameTypes.AbilityID)cardToGenerate.abilityId == GameTypes.AbilityID.drawCreature)
            cardToGenerate.abilityId = (int)GameTypes.AbilityID.nothing;
        else cardToGenerate.abilityId++;
        
        UpdateAbilityPreview();
    }
    
    
    private void OnAddButtonPressed()
    {
        var tempCard = Mediator.Instance.GenerateCard(cardToGenerate);
       AddEntry(tempCard);
       
        resultDeck.cardArray.Add(tempCard);
        
        ResetGiantCard();
    }

    private async void OnExitButtonPress()
    {
        await Mediator.Instance.SavePlayerDeck(resultDeck);
        Mediator.Instance.NewScene(GameTypes.ScenesID.MainMenu);
    }
    #endregion
    
    private void UpdateAbilityPreview()
    { 
        _displayAbility = Mediator.Instance.GetAbilityButton((GameTypes.AbilityID)cardToGenerate.abilityId);
        _description.Text = Mediator.Instance.GetAbilityInfo((GameTypes.AbilityID)cardToGenerate.abilityId).descritpion;
    }


    private void ResetGiantCard()
    {
        cardToGenerate.attack = 0;
        cardToGenerate.health = 1;
        cardToGenerate.name = "Insert Name";
        cardToGenerate.abilityId = (int)GameTypes.AbilityID.nothing;
    }

    private void InitDeckPreview()
    {
        if (resultDeck == null)
            return;
        
        foreach(Card c in  resultDeck.cardArray)
            AddEntry(c);
    }
    public void AddEntry(Card card)
    {
        var entry = _entryScene.Instantiate<CreaturePreview>();
        entry.Initialize(this);
        entry.SetNewPreview(card);
        _deckPreviewContainer.AddChild(entry);
    }
    
    public void RemoveEntry(CreaturePreview preview)
    {
        foreach(var c in _deckPreviewContainer.GetChildren())
            if (c == preview)
            {
                _deckPreviewContainer.RemoveChild(c);
                c.QueueFree();
            }
    }

    public void ShowDeckEntryPreview(Card c, Vector2 position)
    {
        _deckEntryPreview = c;
        _deckEntryPreview.SetGlobalPosition(position);
        GD.Print($"Entry preview position:  {_deckEntryPreview.GetGlobalPosition()}");
        _deckEntryPreview.Show();
    }
    
    public void HideDeckEntryPreview()
    {
        _deckEntryPreview.Hide();
    }
}
