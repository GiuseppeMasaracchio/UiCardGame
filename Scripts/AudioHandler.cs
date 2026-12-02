using Godot;
using System;

public partial class AudioHandler : Node
{
	private AudioStreamPlayer _musicPlayer, _effectsPlayer;
	private AudioStream cardPlayedClip = GD.Load<AudioStream>("res://Audio/CardPlayed.wav");
	private AudioStream cardDrawnClip = GD.Load<AudioStream>("res://Audio/CardDrawn.mp3");

	public override void _Ready()
	{
		_musicPlayer = new();
		_musicPlayer.Bus = "Music";
		
		_effectsPlayer = new();
		_effectsPlayer.Bus = "Effects";
	}

	public void StartSoundClip(GameTypes.AudioID audioId)
	{
		switch (audioId)
		{
			case GameTypes.AudioID.cardDrawn:
				StartCardDrawnSoundEffect();
				break;
			case GameTypes.AudioID.cardPlayed:
				StartCardPlayedSoundEffect();
				break;
		}
	}
	
	private void StartCardDrawnSoundEffect()
	{
		_effectsPlayer.Stream = cardDrawnClip;
		_musicPlayer.Play();
	}

	private void StartCardPlayedSoundEffect()
	{
		_effectsPlayer.Stream = cardPlayedClip;
		_effectsPlayer.PitchScale = (float)GD.RandRange(0.5f, 1.5f);
		_musicPlayer.Play();
	}
}
