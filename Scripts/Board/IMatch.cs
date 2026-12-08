using System.Threading.Tasks;

public interface IMatch
{
	int activePlayer { get; set; }
	bool hasPlayerDrawn { get; set; }
	Task OnPassButtonPress();
	Task End(string winner);
	void Start();

}
