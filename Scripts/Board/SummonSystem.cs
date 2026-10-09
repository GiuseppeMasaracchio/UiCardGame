using Godot;
using System;

public partial class SummonSystem (BoardReferences boardRef) : Node
{
	public bool IsSummoning()
	{
		return boardRef._creatureToSummon != null;
	}
	public void SetCreature(Card c)
	{
		if (boardRef._creatureToSummon != null) return;
		if (!boardRef.hasP1Drawn) return;
				
		if (c.body.GetSacrifices() > boardRef._p1.slotsContainer.GetCreaturesCount())
		{
			boardRef._communicationLabel.NewHint("Not enough creatures\nto sacrifice");
			return;
		}

		string hint = (c.body.GetSacrifices() == boardRef.removedCreaturesQueue.Count)
			? "Select a slot"
			: $"Sacrifice {c.body.GetSacrifices() - boardRef.removedCreaturesQueue.Count} more";
					
		boardRef._communicationLabel.NewHint(hint);
				
		Mediator.Instance.StartHighlighting(c);
		//c.Highlighted(true);
		boardRef._creatureToSummon = c;
	}
	public void SetSlot(EmptySlot s)
	{
		if (boardRef._creatureToSummon == null) return;
		if (boardRef._creatureToSummon.body.GetSacrifices() != boardRef.removedCreaturesQueue.Count) return;
				
		Mediator.Instance.StopHightlighting(boardRef._creatureToSummon);
		//boardRef._creatureToSummon.Highlighted(false);
		boardRef._creatureToSummon.GetAdoptedFrom(s);
		boardRef._creatureToSummon.lastBoardIndex = s.GetIndex();
				
		boardRef._creatureToSummon = null;
		boardRef.removedCreaturesQueue.Clear();
	}

	public void SacrificeCreature(Card c)
	{
		if (!boardRef.hasP1Drawn) return;
		
		boardRef.removedCreaturesQueue.Add(c);
		//se è un token rimettilo nel mazzo
		c.GetAdoptedFrom(c.isToken ? boardRef._p1.tokensDeck : boardRef._p1.removedDeck);
				
				
		string hint = (c.body.GetSacrifices() == boardRef.removedCreaturesQueue.Count) ? 
			"Select a slot"
			: 
			$"Sacrifice {c.body.GetSacrifices() - boardRef.removedCreaturesQueue.Count} more";
					
		boardRef._communicationLabel.NewHint(hint);
	}

	public void Cancel()
	{
		if (boardRef._creatureToSummon == null) return;
				
		Mediator.Instance.StopHightlighting(boardRef._creatureToSummon);
		//boardRef._creatureToSummon.Highlighted(false);

		foreach (Card c in boardRef.removedCreaturesQueue)
		{
			if(c.isToken) c.ShowBack(false);
			c.GetAdoptedFrom(boardRef._p1.slotsContainer.GetChild(c.lastBoardIndex));
		}
				
		boardRef._creatureToSummon = null;
		boardRef.removedCreaturesQueue.Clear();
	}
}
