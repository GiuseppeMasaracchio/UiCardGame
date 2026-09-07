// using Godot;
// using System.Threading.Tasks;
//
// public partial class Match (BoardReferences boardRef) : Node
// {
// 	public void Start()
// 	{
// 		boardRef._p1.DrawStartingHand();
// 		boardRef._p2.DrawStartingHand();
//
// 		boardRef.activePlayer = GD.RandRange(1, 2);
// 	}
//
// 	public void PassButtonPressed()
// 	{
// 		PassTurn();
// 		boardRef._passButton.Reset();
// 	}
// 			
// 	private void PassTurn()
// 	{
// 		if (boardRef._creatureToSummon != null) return;
// 		if (boardRef.activePlayer == 1 && !boardRef.hasP1Drawn) return;
// 					
// 		if (boardRef.canAttack) boardRef.Fight();
// 		else boardRef.canAttack = true;
//
// 		boardRef.activePlayer = (boardRef.activePlayer == 1) ? 2 : 1;
// 	}
// 				
// 	public async void OnActivePlayerChange()
// 	{
// 		if (boardRef.activePlayer == 2)
// 		{
// 			boardRef._communicationLabel.NewHint("Player2 is playing");
// 			boardRef._p2.StartTurn();
// 			await boardRef._p2.PlayTurn();
// 			PassTurn();
// 			boardRef._communicationLabel.NewHint("Player2 turn ended");
// 			return;
// 		}
// 					
// 		boardRef._p1.StartTurn();
// 		boardRef.hasP1Drawn = false;
// 		boardRef._communicationLabel.NewHint("Select a deck to draw");
// 		boardRef._passButton.Reset();
// 	}
//
// 	public async void End(string winner)
// 	{
// 		boardRef.activePlayer = 0;
//
// 		boardRef._communicationLabel.NewHint($"{winner} wins!");
// 		await Task.Delay(1500);
// 		GetTree().Quit();
// 	}
// }
