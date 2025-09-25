using Godot;
using System;

public partial class ToolButton : TextureButton
{
	[Export]public Tools.Tool Tool;
	[Export]public CropData Seed;

	private Label _quantityText;

	public override void _Ready()
	{
		_quantityText = GetNode<Label>("QuantityText");

		_quantityText.Text = "";
		PivotOffset = Size / 2;

		Pressed += OnPressed;
		MouseExited += OnMouseExited;
		MouseEntered += OnMouseEntered;

		GameManager.Instance.OnChangeSeedQuantity += OnChangeSeedQuantity;
	}

	public override void _ExitTree()
	{
		GameManager.Instance.OnChangeSeedQuantity -= OnChangeSeedQuantity;
	}

	private void OnMouseEntered()
	{
		Scale = new Vector2(1.05f, 1.05f);
	}


	private void OnMouseExited()
	{
		Scale = Vector2.One;
	}


	private void OnPressed()
	{
		GameManager.Instance.EmitSignal(GameManager.SignalName.OnSetPlayerTool,(int)Tool, Seed);
	}

	private void OnChangeSeedQuantity(CropData cropData, int quantity)
	{
		if (Seed != cropData)
		{
			return;
		}
		_quantityText.Text = quantity.ToString();
	}

}
