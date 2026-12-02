using Godot;

public partial class SummonSystem (BoardReferences boardRef) : Node
{
	public Card _creatureToSummon;
	public System.Collections.Generic.List<Card> removedCreaturesQueue = new();

	public EmptySlot slotForFusion;
	public Card fusionToSummon;
	
	#region Fusions

	public void StartHighlitingSlotForFusion()
	{
		if (slotForFusion == null) return;
		
		Mediator.Instance.StartHighlighting(slotForFusion);
	}

	public void StopHighlightingSlotForFusion()
	{
		Mediator.Instance.StopHighlighting(slotForFusion);
	}
	
	#endregion

	public bool IsSummoning()
	{
		return _creatureToSummon != null;
	}
	public void SetCreature(Card c)
	{
		if (_creatureToSummon != null) return;
		if (!boardRef.hasP1Drawn) return;
				
		if (c.body.GetSacrifices() > boardRef._p1.slotsContainer.GetCreaturesCount())
		{
			boardRef._communicationLabel.NewHint("Not enough creatures\nto sacrifice");
			return;
		}

		int remaining = c.body.GetSacrifices() - removedCreaturesQueue.Count;

		string hint = remaining <= 0
			? "Select a slot"
			: $"Sacrifice {remaining} more";
		
		boardRef._communicationLabel.NewHint(hint);
				
		Mediator.Instance.StartHighlighting(c);
		_creatureToSummon = c;
	}
	public void SetSlot(EmptySlot s)
	{
		if (_creatureToSummon == null) return;
		if (_creatureToSummon.body.GetSacrifices() != removedCreaturesQueue.Count) return;
				
		Mediator.Instance.StopHighlighting(_creatureToSummon);
		_creatureToSummon.TransferTo(s);
		
		Mediator.Instance.StartSoundClip(GameTypes.AudioID.cardPlayed);
				
		_creatureToSummon = null;
		removedCreaturesQueue.Clear();
	}

	public void SacrificeCreature(Card c)
	{
		if (!boardRef.hasP1Drawn) return;
		int remainingSacrifices = _creatureToSummon.body.GetSacrifices() - removedCreaturesQueue.Count;
		
		if(remainingSacrifices == 0) return;
		
		removedCreaturesQueue.Add(c);
		//se è un token rimettilo nel mazzo
		c.TransferTo(c.isToken ? boardRef._p1.tokensDeck : boardRef._p1.removedDeck);
				

		string hint = remainingSacrifices <= 0
			? "Select a slot"
			: $"Sacrifice {remainingSacrifices} more";
					
		boardRef._communicationLabel.NewHint(hint);
	}

	public void SetFusion(Card fusion)
	{
		int idx = slotForFusion.GetIndex();
		var sacrifice1 = boardRef._p1.slotsContainer.GetElementAtIndex(idx - 1) as Card;
		var sacrifice2 = boardRef._p1.slotsContainer.GetElementAtIndex(idx + 1) as Card;
		
		sacrifice1.TransferTo(boardRef._p1.removedDeck);
		sacrifice2.TransferTo(boardRef._p1.removedDeck);
		
		fusion.TransferTo(slotForFusion);
		
		Mediator.Instance.StopHighlightingSlotForFusion();
	}

	public void Cancel()
	{
		if (_creatureToSummon == null) return;
				
		Mediator.Instance.StopHighlighting(_creatureToSummon);

		foreach (Card c in removedCreaturesQueue)
		{
			if(c.isToken) c.ShowBack(false);
			c.TransferTo(boardRef._p1.slotsContainer.GetChild(c.lastBoardIndex));
		}
				
		_creatureToSummon = null;
		removedCreaturesQueue.Clear();
	}
}
