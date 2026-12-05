using System.Threading.Tasks;
using Godot;
using Godot.Collections;

public partial class BoardReferences : Control
{
    [Export] public PlayerReferences _playersRef, _opponentsRefs;

    [ExportGroup("UI")] 
    [Export] public Healthbar _healthbar;
    [Export] public PassButton _passButton;
    [Export] public CommunicationLabel _communicationLabel, _abilityDetailsLabel;
    [Export] public SelectionArrow _selectionArrow;


    public bool isHardMode = false;
    public bool isMultiplayer = false;
    public bool isServer;

    public string assignedGroup = "P1";

    //AdditionalScripts
    public MatchSystem matchSystem;
    public SummonSystem summonSystem;

    //Provvisorio
    public override void _Input(InputEvent @event)
    {
        if (Input.IsActionJustPressed("Esc"))
            GetTree().Quit();

        if (Input.IsActionJustPressed("Right Click"))
            summonSystem.Cancel();
    }

    public override void _Ready()
    {
        if (isMultiplayer)
        {
            isServer = Multiplayer.GetUniqueId() == 1;

            if (!isServer)
            {
                assignedGroup = "P2";
                //Flip board
                RotationDegrees += 180;
                Position = Size;
                //Flip UI
                _healthbar.RotationDegrees += 180;
                _passButton.RotationDegrees += 180;
                _communicationLabel.RotationDegrees += 180;
                _abilityDetailsLabel.RotationDegrees += 180;
            }
        }

        Mediator.Instance.SetBoardRefrences(this);

        matchSystem = new MatchSystem(this);
        summonSystem = new SummonSystem(this);
        
        _playersRef.SetBoardReferences(this);
        _opponentsRefs.SetBoardReferences(this);
        
        matchSystem.Start();
    }
}