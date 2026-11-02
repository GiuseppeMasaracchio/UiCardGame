using Godot;

public partial class DeckBuilder : Control
{
    [Export] private Card _previewCard;
    [Export] private LineEdit nameEdit;
    [Export] private Button confirmButton;
    [ExportGroup("BodyButtons")] 
    [Export] private Button attackBuff, attackNerf, healthBuff, healthNerf;

    [ExportGroup("AbilityButtons")] 
    [Export] private Button _previousButton, nextButton;
    [Export] private AbilityButton _abilityButton;
    [Export] private Label _description;

    private Deck currentDeck;

    private int health  {
        get => health;
        set
        {
            if (health == value) return;
            _previewCard.body.SetStats(_previewCard.body.GetAttack(),  health);
        }
    }

    private int attack
    {
        get => attack;
        set
        {
            if (attack == value) return;

            _previewCard.body.SetStats(attack,  _previewCard.body.GetHealth());
        }
    }

    
    
    private string name 
    {
        get => name;
        set
        {
            if (value == name) return;
            _previewCard.body.SetName(name);
        }
    }


    private AbilitiesRef.AbilityID ability
    {
        get => ability;
        set
        {
            if (ability == value) return;
            _abilityButton = Mediator.Instance.GetAbilityButton(ability);
            _description.Text = Mediator.Instance.GetAbilityInfo(ability).descritpion;
        }
    }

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
        attackBuff.Pressed += () =>
        {
            if (attack + health - 1 > 3) return;
            attack++;
        };
        attackNerf.Pressed += () =>
        {
            if (attack == 0) return;
            attack--;
        };

        //Health buttons
        healthBuff.Pressed += () =>
        {
            if (attack + health - 1 > 3) return;
            health++;
        };
        healthNerf.Pressed += () =>
        {
            if (health == 1) return;
            health--;
        };

        //Name edit
        nameEdit.TextChanged += (newText) =>
        {
            name =  newText;
        };

        //Ability buttons
        _previousButton.Pressed += () =>
        {
            if (ability == AbilitiesRef.AbilityID.nothing)
                ability = AbilitiesRef.AbilityID.drawCreature;
            else ability--;
        };
        nextButton.Pressed += () =>
        {
            if(ability == AbilitiesRef.AbilityID.drawCreature)
                ability = AbilitiesRef.AbilityID.nothing;
            else ability++;
        };
        
        confirmButton.Pressed += () =>
        {
            var tempCard = Mediator.Instance.GenerateCard(name, attack, health, ability, "P1");
            tempCard.GetAdoptedFrom(currentDeck);
            currentDeck.cardArray.Add(tempCard);
            ResetPreviewCard();
        };
    }

    private void ResetPreviewCard()
    {
        attack = 0;
        health = 1;
        name = "Insert\nName";
        ability = AbilitiesRef.AbilityID.nothing;
    }

   
}
