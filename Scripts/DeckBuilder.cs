using Godot;

public partial class DeckBuilder : Control
{
    [Export] private Card _previewCard;
    [Export] private LineEdit nameEdit;
    [Export] private Button confirmButton;
    [ExportGroup("BodyButtons")] 
    [Export] private Button attackBuff, attackNerf, healthBuff, healthNerf;

    [ExportGroup("AbilityButtons")] 
    [Export] private Button _previousAbilityButton, _nextAbilityButton;
    [Export] private AbilityButton _abilityButton;
    [Export] private Label _description;

    public Deck currentDeck;

    private int health;

    private int attack;
    private string name;
    private AbilitiesRef.AbilityID ability;

    private int sacrifices => (attack + health + _abilityButton.currentAbilityInfo.minSacrifices) - 1;
    
    
    
    public override void _Ready()
    {
        currentDeck = Mediator.Instance.LoadPlayerDeck() ?? new Deck();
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
        nameEdit.TextChanged += (newText) =>
        {
            name =  newText;
            _previewCard.body.SetName(name);
        };

        //Ability buttons
        _previousAbilityButton.Pressed += OnPreviusAbilityButtonPressed;
        _nextAbilityButton.Pressed += OnNextAbilityAbilityButtonPressed;

        confirmButton.Pressed += OnConfirmPressed;
    }

    private void OnAttackBuffButtonPressed()
    {
        if (attack + health - 1 > 3) return;
        attack++;
        
        _previewCard.body.SetStats(attack,  _previewCard.body.GetHealth());
    }
    private void OnAttackNerfButtonPressed()
    {
        if (attack == 0) return;
        attack--;
        
        _previewCard.body.SetStats(attack,  _previewCard.body.GetHealth());
    }

    private void OnHealthBuffButtonPressed()
    {
        if (attack + health - 1 > 3) return;
        health++;
        
        _previewCard.body.SetStats(_previewCard.body.GetAttack(),  health);
    }

    private void OnHealthNerfButtonPressed()
    {
        if (health == 1) return;
        health--;

        _previewCard.body.SetStats(_previewCard.body.GetAttack(),  health);
    }

    private void OnPreviusAbilityButtonPressed()
    {
        if (ability == AbilitiesRef.AbilityID.nothing)
            ability = AbilitiesRef.AbilityID.drawCreature;
        else ability--;
        
        UpdateAbilityPreview();
    }

    private void OnNextAbilityAbilityButtonPressed()
    {
        if(ability == AbilitiesRef.AbilityID.drawCreature)
            ability = AbilitiesRef.AbilityID.nothing;
        else ability++;
        
        UpdateAbilityPreview();
    }
    
    private void UpdateAbilityPreview()
    { 
        _abilityButton = Mediator.Instance.GetAbilityButton(ability);
        _description.Text = Mediator.Instance.GetAbilityInfo(ability).descritpion;
    }

    private void OnConfirmPressed()
    {
        var tempCard = Mediator.Instance.GenerateCard(name, attack, health, ability, "P1");
        tempCard.GetAdoptedFrom(currentDeck);
        currentDeck.cardArray.Add(tempCard);
        ResetPreviewCard();
    }

    private void ResetPreviewCard()
    {
        attack = 0;
        health = 1;
        name = "Insert Name";
        ability = AbilitiesRef.AbilityID.nothing;
    }

   
}
