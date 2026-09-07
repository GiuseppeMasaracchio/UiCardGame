using System.Threading.Tasks;
using Godot;
using Godot.Collections;

public partial class BoardReferences : Node
{
    [Export] public PlayerReferences _p1, _p2;
    
    [ExportGroup("UI")] [Export] private Healthbar _healthbar;
    [Export] private PassButton _passButton;
    [Export] public CommunicationLabel _communicationLabel;
    
    private Card _creatureToSummon;
    private Dictionary<Card, int> removedCreaturesQueue = new();
    
    private int _aP;
    private int activePlayer
    {
        get => _aP;
        set
        {
            if (_aP == value) return;
            _aP = value;
            OnActivePlayerChange();
        }
    }

    private bool hasP1Drawn;
    private bool canAttack;

    public override void _Ready()
    {
        Mediator.Instance.SetMatch(this);
        StartMatch();
    } 

    #region Match 
        private void StartMatch()
        {
            _p1.DrawStartingHand();
            _p2.DrawStartingHand();
            activePlayer = GD.RandRange(1, 2);
        }

        public void PassButtonPressed()
        {
            PassTurn();
            _passButton.Reset();
        }

        public void PassTurn()
        {
            if (_creatureToSummon != null) return;
            if (activePlayer == 1 && !hasP1Drawn) return;
            if (canAttack) Fight();
            else canAttack = true;
            activePlayer = activePlayer == 1 ? 2 : 1;
        }

        private async void OnActivePlayerChange()
        {
            if (activePlayer == 2)
            {
                _communicationLabel.NewHint("Player2 is playing");
                _p2.StartTurn();
                await _p2.PlayTurn();
                PassTurn();
                _communicationLabel.NewHint("Player2 turn ended");
                return;
            }

            _p1.StartTurn();
            hasP1Drawn = false;
            _communicationLabel.NewHint("Select a deck to draw");
            _passButton.Reset();
        }

        public async void EndMatch(string winner)
        {
            activePlayer = 0;
            _communicationLabel.NewHint($"{winner} wins!");
            await Task.Delay(1500);
            GetTree().Quit();
        } 
    #endregion 
    
    #region Summoning 
        public bool IsSummoning()
        {
            return _creatureToSummon != null;
        }

        public void SetCreatureToSummon(Card c)
        {
            if (_creatureToSummon != null) return;
            if (!hasP1Drawn) return;
            
            if (c.body.GetSacrifices() > _p1.slotsContainer.GetCreaturesCount())
            {
                _communicationLabel.NewHint("Not enough creatures\nto sacrifice");
                return;
            }

            var hint = c.body.GetSacrifices() == removedCreaturesQueue.Count
                ? "Select a slot"
                : $"Sacrifice {c.body.GetSacrifices() - removedCreaturesQueue.Count} more";
            
            _communicationLabel.NewHint(hint);
            
            c.Highlighted(true);
            _creatureToSummon = c;
        }

        public void SetSlotToSummon(EmptySlot s)
        {
            if (_creatureToSummon == null) return;
            if (_creatureToSummon.body.GetSacrifices() != removedCreaturesQueue.Count) return;
            
            _creatureToSummon.Highlighted(false);
            _creatureToSummon.GetAdoptedFrom(s);
            
            _creatureToSummon = null;
            removedCreaturesQueue.Clear();
        }

        public void SacrificeCreature(Card c)
        {
            if (!hasP1Drawn) return; 
            
            //Serve un modo per non far sacrificare più carte del necessario
            removedCreaturesQueue.Add(c, c.GetParent().GetIndex()); 
            
            //se è un token rimettilo nel mazzo
            c.GetAdoptedFrom(c.isToken ? _p1.tokensDeck : _p1.removedDeck);
            
            string hint = (c.body.GetSacrifices() == removedCreaturesQueue.Count) ? 
                "Select a slot" : $"Sacrifice {c.body.GetSacrifices() - removedCreaturesQueue.Count} more"; 
            
            _communicationLabel.NewHint(hint); 
        }

        public void CancelSummoning()
        {
            if (_creatureToSummon == null) return; 
            _creatureToSummon.Highlighted(false);
            foreach (var kvp in removedCreaturesQueue)
            {
                if(kvp.Key.isToken) 
                    kvp.Key.ShowBack(false); 
                
                kvp.Key.GetAdoptedFrom(_p1.slotsContainer.GetChild(kvp.Value));
            } 
            _creatureToSummon = null; removedCreaturesQueue.Clear();
        } 
    #endregion

    public void DrawFormDeck(Deck d)
    {
        if (activePlayer != 1 
            || d.GetParent().IsInGroup("P2")) return; 
        if (removedCreaturesQueue.Count != 0 || hasP1Drawn) return;
        if (d.cardArray.Count == 0)
        {
            _communicationLabel.NewHint("This deck is empty"); 
            return;
        } 
        _p1.DrawFrom(d); 
        hasP1Drawn = true; 
        _communicationLabel.NewHint("Select a card");
    }

    public void OnAbilityClick(AbilityButton ab)
    {
        if (ab.owner.IsInGroup("P2")) return; 
        if (ab.owner.GetState() != CardStates.StatesEnum.onBoard) return; 
        if (ab.currentAbility.manaCost > _p1.manabar.currentMana) return; 
        _p1.manabar.SpendMana(ab.currentAbility.manaCost); 
        ab.currentAbility.Activate(ab.owner, _p1, _p2);
    } 
    #region Fighting 
        Card attacker, defender;

        private void Fight()
        {
            if (activePlayer == 1) { 
                Player1Fights(); 
                return; 
            }
            Player2Fights();
        }

        private void Player1Fights()
        {
            for (int i = 0; i < 4; i++)
            {
                attacker = _p1.slotsContainer.GetCardAtIndex(i); 
                if (attacker == null) continue; 
                
                defender = _p2.slotsContainer.GetCardAtIndex(i);
                if (defender == null)
                {
                    _healthbar.DamagePlayer2(attacker.body.GetAttack()); continue;
                } 
                var newHealth = defender.body.GetHealth() - attacker.body.GetAttack();
                if (newHealth <= 0)
                {
                    defender.GetAdoptedFrom(_p2.removedDeck); continue; 
                } 
                defender.body.SetStats(defender.body.GetAttack(), newHealth);
            }
        }

        private void Player2Fights()
        {
            for (int i = 0; i < 4; i++)
            {
                attacker = _p2.slotsContainer.GetCardAtIndex(i); 
                if (attacker == null) continue; 
                defender = _p1.slotsContainer.GetCardAtIndex(i);
                if (defender == null)
                {
                    _healthbar.DamagePlayer1(attacker.body.GetAttack()); continue;
                } 
                int newHealth = defender.body.GetHealth() - attacker.body.GetAttack();
                if (newHealth <= 0)
                {
                    defender.GetAdoptedFrom(_p1.removedDeck); continue; 
                    
                } 
                defender.body.SetStats(defender.body.GetAttack(), newHealth);
            }
        } 
    #endregion 
}