using Godot;

public partial class DeckBuilder : Control
{
    [Export] private Card _previewCard;
    [Export] private LineEdit _nameEdit;
    [Export] private Button _addButton, _exitButton;
    [ExportGroup("BodyButtons")] 
    [Export] private Button attackBuff, attackNerf, healthBuff, healthNerf;

    [ExportGroup("AbilityButtons")] 
    [Export] private Button _previousAbilityButton, _nextAbilityButton;
    [Export] private AbilityButton _displayAbility;
    [Export] private Label _description;

    public Deck currentDeck;
    
    private GameTypes.CardInfo cardToGenerate;

    private int sacrifices => (cardToGenerate.attack + cardToGenerate.health + _displayAbility.currentAbilityInfo.minSacrifices) - 1;
    
    
    
    public override void _Ready()
    {
        InitButtons();
        ResetPreviewCard();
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
            _previewCard.body.SetName(newText);
        };

        //Ability buttons
        _previousAbilityButton.Pressed += OnPreviusAbilityButtonPressed;
        _nextAbilityButton.Pressed += OnNextAbilityAbilityButtonPressed;

        _addButton.Pressed += OnAddPressed;
        _exitButton.Pressed += () => Mediator.Instance.SavePlayerDeck(currentDeck);
    }

    private void OnAttackBuffButtonPressed()
    {
        if (cardToGenerate.attack + cardToGenerate.health - 1 > 3) return;
        cardToGenerate.attack++;
        
        _previewCard.body.SetStats(cardToGenerate.attack,  _previewCard.body.GetHealth());
    }
    private void OnAttackNerfButtonPressed()
    {
        if (cardToGenerate.attack == 0) return;
        cardToGenerate.attack--;
        
        _previewCard.body.SetStats(cardToGenerate.attack,  _previewCard.body.GetHealth());
    }

    private void OnHealthBuffButtonPressed()
    {
        if (cardToGenerate.attack + cardToGenerate.health - 1 > 3) return;
        cardToGenerate.health++;
        
        _previewCard.body.SetStats(_previewCard.body.GetAttack(),  cardToGenerate.health);
    }

    private void OnHealthNerfButtonPressed()
    {
        if (cardToGenerate.health == 1) return;
        cardToGenerate.health--;

        _previewCard.body.SetStats(_previewCard.body.GetAttack(),  cardToGenerate.health);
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
    
    private void UpdateAbilityPreview()
    { 
        _displayAbility = Mediator.Instance.GetAbilityButton((GameTypes.AbilityID)cardToGenerate.abilityId);
        _description.Text = Mediator.Instance.GetAbilityInfo((GameTypes.AbilityID)cardToGenerate.abilityId).descritpion;
    }

    private void OnAddPressed()
    {
        var tempCard = Mediator.Instance.GenerateCard(cardToGenerate);
        tempCard.TransferTo(currentDeck);
        currentDeck.cardArray.Add(tempCard);
        ResetPreviewCard();
    }

    private void ResetPreviewCard()
    {
        cardToGenerate.attack = 0;
        cardToGenerate.health = 1;
        cardToGenerate.name = "Insert Name";
        cardToGenerate.abilityId = (int)GameTypes.AbilityID.nothing;
    }

   
}
