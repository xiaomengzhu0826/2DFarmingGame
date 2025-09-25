using Godot;
using System;

public partial class Menu : Control
{
	private Button _playButton;
	private Button _quitButton;

	public override void _Ready()
	{
		_playButton = GetNode<Button>("PlayButton");
		_quitButton = GetNode<Button>("QuitButton");

		_playButton.Pressed += PlayButtonPressed;
		_quitButton.Pressed += QuitButtonPressed;
	}

    private void QuitButtonPressed()
    {
		GetTree().Quit();
    }


    private void PlayButtonPressed()
    {
		GetTree().ChangeSceneToFile("res://Scenes/Scene1/Scene1.tscn");
    }

}
