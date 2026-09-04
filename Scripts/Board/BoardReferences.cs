using System.Threading.Tasks;
using Godot;
using Godot.Collections;

public partial  class BoardReferences : Node 
{
	[Export] public PlayerReferences _p1, _p2;
	
	[ExportGroup("UI")]
	[Export] private Healthbar _healthbar;
	[Export] private PassButton _passButton;
	[Export] public CommunicationLabel _communicationLabel;
	
	private Card _creatureToSummon = null;
	private Dictionary<Card, int> removedCreaturesQueue = new();
	
	private int activePlayer = 0;
	private int _aP
	{
		get => activePlayer;
		set
		{
			if (activePlayer == value) return;
			activePlayer = value;
			OnActivePlayerChange();
		}
	}

	private bool hasP1Drawn = false;
	private bool canAttack = false;

	public void BoardReference(Deck p1Creatures, Deck p2Creatures)
	{
		if(p1Creatures != null) 
			_p1.creaturesDeck = p1Creatures;
		
		if(p2Creatures != null) 
			_p2.creaturesDeck = p2Creatures ;
	}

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
	
		public void PassTurn()
		{
			if (_creatureToSummon != null) return;
			if (activePlayer != 1) return;
			if (!hasP1Drawn) return;
			
			if (canAttack) Fight();
			else canAttack = true;

			activePlayer = activePlayer == 1 ? 2 : 1;
		}
		
		private async void OnActivePlayerChange()
		{
			if (activePlayer == 2)
			{
				Mediator.Instance.PrintNewHint("Player2 is playing");
				_p2.StartTurn();
				await _p2.PlayTurn();
				PassTurn();
				Mediator.Instance.PrintNewHint("Player2 turn has ended");
				return;
			}
			
			_p1.StartTurn();
			hasP1Drawn = false;
			Mediator.Instance.PrintNewHint("Select a deck to draw");
			_passButton.ResetTimer();
		}

		public async void EndMatch(string winner)
		{
			activePlayer = 0;
			
			Mediator.Instance.PrintNewHint($"{winner} wins!");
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
			if (!hasP1Drawn) return;
			
			if (c.body.GetSacrifices() > _p1.slotsContainer.GetCreaturesCount())
			{
				Mediator.Instance.PrintNewHint("Not enough creatures\nto sacrifice!");
				return;
			}
			
			if(c.body.GetSacrifices() == removedCreaturesQueue.Count)
				Mediator.Instance.PrintNewHint("Select a slot");
			else 
				Mediator.Instance.PrintNewHint($"Sacrifice {c.body.GetSacrifices() - removedCreaturesQueue.Count} more");
			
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
			
			removedCreaturesQueue.Add(c, c.GetParent().GetIndex());
			
			//se è un token rimettilo nel mazzo
			c.GetAdoptedFrom(c.isToken ? _p1.tokensDeck : _p1.removedDeck);
			
			if(_creatureToSummon.body.GetSacrifices() != removedCreaturesQueue.Count)
				Mediator.Instance.PrintNewHint($"Sacrifice {_creatureToSummon.body.GetSacrifices() - removedCreaturesQueue.Count} more");
			else
				Mediator.Instance.PrintNewHint("Select a slot");
		}

		public void CancelSummoning()
		{
			if (_creatureToSummon == null) return;
			
			_creatureToSummon.Highlighted(false);

			foreach (var kvp in removedCreaturesQueue)
			{
				if(kvp.Key.isToken) kvp.Key.ShowBack(false);
				kvp.Key.GetAdoptedFrom(_p1.slotsContainer.GetChild(kvp.Value));
			}
			
			_creatureToSummon = null;
			removedCreaturesQueue.Clear();
		}
	#endregion

	public void DrawFormDeck(Deck d)
	{
		if (removedCreaturesQueue.Count != 0
		    || hasP1Drawn) return;

		_p1.DrawFrom(d);
		hasP1Drawn = true;
	}

	#region Fighting
		Card attacker, defender;
		private void Fight()
		{
			if (activePlayer == 1)
			{
				Player1Fights();
				return;
			}
			Player2Fights();
		}

		private void Player1Fights()
		{
			for (int i = 0; i < _p1.slotsContainer.GetChildCount(); i++)
			{
				attacker = _p1.slotsContainer.GetCardAtIndex(i);
				if (attacker == null) continue;
					
				defender = _p2.slotsContainer.GetCardAtIndex(i);
				if(defender == null)
				{
					_healthbar.AttackPlayer2(attacker.body.GetAttack());
					continue;
				}

				var newHealth = defender.body.GetHealth() - attacker.body.GetAttack();
				if (newHealth <= 0)
				{
					defender.GetAdoptedFrom(_p2.removedDeck);
					continue;
				}
					
				defender.body.SetStats(defender.body.GetAttack(), newHealth);
			}
		}

		private void Player2Fights()
		{
			for (int i = 0; i < _p2.slotsContainer.GetChildCount(); i++)
			{
				attacker = _p2.slotsContainer.GetCardAtIndex(i);
				if (attacker == null) continue;
				
				defender = _p1.slotsContainer.GetCardAtIndex(i);
				if (defender == null)
				{
					_healthbar.AttackPlayer1(attacker.body.GetAttack());
					continue;
				}

				int newHealth = defender.body.GetHealth() - attacker.body.GetAttack();
				if (newHealth <= 0)
				{
					defender.GetAdoptedFrom(_p1.removedDeck);
					continue;
				}
				
				defender.body.SetStats(defender.body.GetAttack(), newHealth);
			}
		}
	#endregion
}
