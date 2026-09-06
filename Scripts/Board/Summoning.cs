using Godot;
using System;

public partial class Summoning : BoardReferences
{
	public bool IsSummoning()
	{
		return _creatureToSummon != null;
	}

	public void SetCreature(Card c)
	{
		if (_creatureToSummon != null) return;
		if (!hasP1Drawn) return;
			
		if (c.body.GetSacrifices() > _p1.slotsContainer.GetCreaturesCount())
		{
			_communicationLabel.NewHint("Not enough creatures\nto sacrifice");
			return;
		}

		string hint = (c.body.GetSacrifices() == removedCreaturesQueue.Count)
			? "Select a slot"
			: $"Sacrifice {c.body.GetSacrifices() - removedCreaturesQueue.Count} more";
				
		_communicationLabel.NewHint(hint);
			
		c.Highlighted(true);
		_creatureToSummon = c;
	}

	public void SetSlot(EmptySlot s)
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
			
			
		string hint = (c.body.GetSacrifices() == removedCreaturesQueue.Count)
			? "Select a slot"
			: $"Sacrifice {c.body.GetSacrifices() - removedCreaturesQueue.Count} more";
				
		_communicationLabel.NewHint(hint);
	}

	public void Cancel()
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
}
