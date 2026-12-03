using Godot;
using System;

public partial class AudioHandler : Node
{
	[Export] private AudioStreamPlayer _musicPlayer, _effectsPlayer;

	[ExportGroup("AudioClips")] 
	[Export] private AudioStream cardDrawnClip, cardRemovedClip, cardPlayedClip;

	
	public void StartSoundClip(GameTypes.AudioID audioId)
	{
		switch (audioId)
		{
			case GameTypes.AudioID.cardDrawn:
				StartCardDrawnSoundEffect();
				break;
			case GameTypes.AudioID.cardRemoved:
				StartCardRemovedSoundEffect();
				break;
			case GameTypes.AudioID.cardPlayed:
				StartCardPlayedSoundEffect();
				break;
		}
	}
	
	private void StartCardDrawnSoundEffect()
	{
		_effectsPlayer.Stream = cardDrawnClip;
		_effectsPlayer.Play();
	}

	private void StartCardRemovedSoundEffect()
	{
		_effectsPlayer.Stream = cardRemovedClip;
		_effectsPlayer.Play();
	}

	private void StartCardPlayedSoundEffect()
	{
		_effectsPlayer.Stream = cardPlayedClip;
		_effectsPlayer.PitchScale = (float)GD.RandRange(0.5f, 1.5f);
		_musicPlayer.Play();
	}
}
