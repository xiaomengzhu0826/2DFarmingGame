using Godot;
using System;

public partial class Tools : Node2D
{
	public enum Tool
	{
		HOE,
		WATER_BUCKET,
		SCYTHE,
		SEED
	}

	private Tool _currentTool;
	private CropData _currentSeed;

	private FarmController _farmController;

	public override void _Ready()
	{
		_farmController = GetParent().GetNode<FarmController>("%FarmController");

		GameManager.Instance.OnSetPlayerTool += SetTool;
		//GameManager.Instance.EmitSignal(GameManager.SignalName.OnSetPlayerTool,(int)Tool.HOE, (CropData)null);
		GameManager.Instance.CallDeferred("emit_signal",GameManager.SignalName.OnSetPlayerTool,(int)Tool.HOE,(CropData)null);
	}

	public void SetTool(Tool tool, CropData seed)
	{
		_currentTool = tool;
		_currentSeed = seed;
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("p1_interact"))
		{
			switch (_currentTool)
			{
				case Tool.HOE:
					_farmController.TryTillTile(GlobalPosition);
					break;
				case Tool.WATER_BUCKET:
					_farmController.TryWaterTile(GlobalPosition);
					break;
				case Tool.SCYTHE:
					_farmController.TryHarvestTile(GlobalPosition);
					break;
				case Tool.SEED:
					_farmController.TrySeedTile(GlobalPosition, _currentSeed);
					break;
			}
		}
	}
}
