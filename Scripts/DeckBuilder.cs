using Godot;

public partial class DeckBuilder : Control
{
    [Export] private LineEdit nameEdit;
    [Export] private Button confirmButton;
    [ExportGroup("BodyButtons")] 
    [Export] private Button attackBuff, attackNerf, healthBuff, healthNerf;

    private int attack = 0, health = 1;
    private string name;
    private AbilitiesRef.AbilityInfo ability;

    private int sacrifices => (attack + health + ability.minSacrifices) - 1;
    
    public override void _Ready()
    {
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

        nameEdit.TextChanged += (newText) =>
        {
            name =  newText;
        };


        confirmButton.Pressed += () => Mediator.Instance.GenerateCard(name, attack, health, ability.id, "P1");
    }
}
