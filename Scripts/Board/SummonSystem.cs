using Godot;

public partial class SummonSystem (BoardReferences boardRef) : Node
{
	public Card _creatureToSummon;
	public System.Collections.Generic.List<Card> removedCreaturesQueue = new();

	public EmptySlot slotForFusion;
	public Card fusionToSummon;

	private int remainingSacrifices;
	private string hint;
	
	#region Fusions
	public void StartHighlitingSlotForFusion()
	{
		if (slotForFusion == null) return;
		
		Mediator.Instance.StartHighlighting(slotForFusion);
	}

	public void StopHighlightingSlotForFusion()
	{
		Mediator.Instance.StopHighlighting();
	}
	
	public void SetFusion(Card fusion)
	{
		int idx = slotForFusion.GetIndex();
		var sacrifice1 = boardRef._playersRef.slotsContainer.GetElementAtIndex(idx - 1) as Card;
		var sacrifice2 = boardRef._playersRef.slotsContainer.GetElementAtIndex(idx + 1) as Card;
		
		sacrifice1.TransferTo(boardRef._playersRef.removedDeck);
		sacrifice2.TransferTo(boardRef._playersRef.removedDeck);
		
		fusion.TransferTo(slotForFusion);
		
		Mediator.Instance.StopHighlightingSlotForFusion();
	}
	#endregion

	public bool IsSummoning()
	{
		return _creatureToSummon != null;
	}
	public void SetCreature(Card c)
	{
		if(!boardRef.assignedGroup.Equals($"P{boardRef.matchSystem.activePlayer}"))
			return;
		if (_creatureToSummon != null) 
			return;
		if (!boardRef.matchSystem.hasPlayerDrawn) 
			return;
		if (!c.IsInGroup(boardRef.assignedGroup)) 
			return;
		
				
		if (c.body.GetSacrifices() > boardRef._playersRef.slotsContainer.GetCreaturesCount())
		{
			boardRef._communicationLabel.NewHint("Not enough creatures\nto sacrifice");
			return;
		}

		remainingSacrifices = c.body.GetSacrifices() - removedCreaturesQueue.Count;

		hint = remainingSacrifices <= 0
			? "Select a slot"
			: $"Sacrifice {remainingSacrifices} more";
		
		boardRef._communicationLabel.NewHint(hint);
				
		Mediator.Instance.StartHighlighting(c);
		_creatureToSummon = c;
		
		if (remainingSacrifices <= 0)
			boardRef._selectionArrow.StartFollowingCursor(_creatureToSummon);
	}
	public void SetSlot(EmptySlot s)
	{
		if (!boardRef.assignedGroup.Equals($"P{boardRef.matchSystem.activePlayer}"))
			return;
		if(!s.IsInGroup(boardRef.assignedGroup)) 
			return;
		
		if (_creatureToSummon == null) 
			return;
		if (_creatureToSummon.body.GetSacrifices() != removedCreaturesQueue.Count) 
			return;
				
		Mediator.Instance.StopHighlighting();
		_creatureToSummon.TransferTo(s);
		
		boardRef._selectionArrow.StopFollowingCursor();
		
		Mediator.Instance.StartSoundClip(GameTypes.AudioID.cardPlayed);
				
		_creatureToSummon = null;
		removedCreaturesQueue.Clear();
	}

	public void SacrificeCreature(Card c)
	{
		if(!boardRef.assignedGroup.Equals($"P{boardRef.matchSystem.activePlayer}"))
			return;
		if (!boardRef.matchSystem.hasPlayerDrawn) 
			return;
		if (!c.IsInGroup(boardRef.assignedGroup)) 
			return;
		
		remainingSacrifices = _creatureToSummon.body.GetSacrifices() - removedCreaturesQueue.Count;
		
		if(remainingSacrifices == 0) return;
		
		removedCreaturesQueue.Add(c);
		//se è un token rimettilo nel mazzo
		c.TransferTo(c.isToken ? boardRef._playersRef.tokensDeck : boardRef._playersRef.removedDeck);
		
		Mediator.Instance.StartSoundClip(GameTypes.AudioID.cardRemoved);
				

		hint = (remainingSacrifices <= 0) ? 
			"Select a slot"
			: $"Sacrifice {remainingSacrifices} more";
					
		boardRef._communicationLabel.NewHint(hint);
	}

	public void Cancel()
	{
		if (_creatureToSummon == null) 
			return;
				
		Mediator.Instance.StopHighlighting();
		
		boardRef._selectionArrow.StopFollowingCursor();

		foreach (Card c in removedCreaturesQueue)
		{
			if(c.isToken) c.ShowBack(false);
			c.TransferTo(boardRef._playersRef.slotsContainer.GetChild(c.lastBoardIndex));
		}
				
		_creatureToSummon = null;
		removedCreaturesQueue.Clear();
	}
}
