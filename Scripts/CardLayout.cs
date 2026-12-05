using Godot;
using System.Threading.Tasks;

public partial class Tutorial : NinePatchRect
{
	[Export] private Card _giantCard;
	[Export] private AnimationPlayer _animator;
	[Export] private Label _label;
	[Export] private Button _nextButton, _skipButton;
	
	private FileAccess _file;
	private int counter = 0;
	private Godot.Collections.Array<string> allLines = new();



	public override void _Ready()
	{
		_skipButton.Pressed += () => Mediator.Instance.NewScene(ScenesReferences.ScenesID.FirstMatch);
		_nextButton.Pressed += LoadNextLine;
		_file = FileAccess.Open("res://Texts/Tutorial.txt", FileAccess.ModeFlags.Read);
		
		
		SetCard();
		SetLabel();
	}

	private void SetCard()
	{
		_giantCard.body.SetAbility(
		Mediator.Instance.GetAbilityButton(
			AbilitiesRef.AbilityID.buffAttack
			)
		);
		
		_giantCard.body.SetSacrifices(2);
	}

	private void SetLabel()
	{
		if (_file == null) return;

		GetAllLines();
		LoadNextLine();
	}
	
	private void GetAllLines()
	{
		while (!_file.EofReached())
			allLines.Add(_file.GetLine());
	}
	
	private async void LoadNextLine()
	{
		if(counter == allLines.Count - 1)
			Mediator.Instance.NewScene(ScenesReferences.ScenesID.FirstMatch);
			
		_label.VisibleCharacters = 0;
		_label.Text = allLines[counter];
		
		switch (counter)
		{
			case 0:
				_animator.Play("CardSacrifices");
				break;
			case 1:
				_animator.Play("CardAttack");
				break;
			case 2:
				_animator.Play("CardHealth");
				break;
			case 3:
				_animator.Play("CardAbility");
				break;
		}

		foreach (char c in _label.Text)
		{
			_label.VisibleCharacters++;
			await Task.Delay(40);
		}
		
		counter++;
	}
}
