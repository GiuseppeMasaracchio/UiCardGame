// using Godot;
// using System;
//
// public partial class Summon (BoardReferences boardRef) : Node
// {
// 	public bool IsSummoning()
// 	{
// 		return boardRef._creatureToSummon != null;
// 	}
// 	public void SetCreature(Card c)
// 	{
// 		if (boardRef._creatureToSummon != null) return;
// 		if (!boardRef.hasP1Drawn) return;
// 				
// 		if (c.body.GetSacrifices() > boardRef._p1.slotsContainer.GetCreaturesCount())
// 		{
// 			boardRef._communicationLabel.NewHint("Not enough creatures\nto sacrifice");
// 			return;
// 		}
//
// 		string hint = (c.body.GetSacrifices() == boardRef.removedCreaturesQueue.Count)
// 			? "Select a slot"
// 			: $"Sacrifice {c.body.GetSacrifices() - boardRef.removedCreaturesQueue.Count} more";
// 					
// 		boardRef._communicationLabel.NewHint(hint);
// 				
// 		c.Highlighted(true);
// 		boardRef._creatureToSummon = c;
// 	}
// 	public void SetSlot(EmptySlot s)
// 	{
// 		if (boardRef._creatureToSummon == null) return;
// 		if (boardRef._creatureToSummon.body.GetSacrifices() != boardRef.removedCreaturesQueue.Count) return;
// 				
// 		boardRef._creatureToSummon.Highlighted(false);
// 		boardRef._creatureToSummon.GetAdoptedFrom(s);
// 				
// 		boardRef._creatureToSummon = null;
// 		boardRef.removedCreaturesQueue.Clear();
// 	}
//
// 	public void SacrificeCreature(Card c)
// 	{
// 		if (!boardRef.hasP1Drawn) return;
// 		//Serve un modo per non far sacrificare più carte denecessario
// 				
// 		boardRef.removedCreaturesQueue.Add(c, c.GetParent().GetIndex());
// 		//se è un token rimettilo nel mazzo
// 		c.GetAdoptedFrom(c.isToken ? boardRef._p1.tokensDeck : boardRef._p1.removedDeck);
// 				
// 				
// 		string hint = (c.body.GetSacrifices() == boardRef.removedCreaturesQueue.Count)
// 			? "Select a slot"
// 			: $"Sacrifice {c.body.GetSacrifices() - boardRef.removedCreaturesQueue.Count} more";
// 					
// 		boardRef._communicationLabel.NewHint(hint);
// 	}
//
// 	public void Cancel()
// 	{
// 		if (boardRef._creatureToSummon == null) return;
// 				
// 		boardRef._creatureToSummon.Highlighted(false);
//
// 		foreach (var kvp in boardRef.removedCreaturesQueue)
// 		{
// 			if(kvp.Key.isToken) kvp.Key.ShowBack(false);
// 			kvp.Key.GetAdoptedFrom(boardRef._p1.slotsContainer.GetChild(kvp.Value));
// 		}
// 				
// 		boardRef._creatureToSummon = null;
// 		boardRef.removedCreaturesQueue.Clear();
// 	}
// }
