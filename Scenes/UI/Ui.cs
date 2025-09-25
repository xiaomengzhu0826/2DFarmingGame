using Godot;
using System;
using System.Collections.Generic;

public partial class Ui : CanvasLayer
{
	private List<ToolButton> _toolButtons = [];
	private HBoxContainer _toolsParentNode;
	private Label _moneyText;
	private Label _dayText;
	private Button _nextDayButton;

	public override void _Ready()
	{
		_toolsParentNode = GetNode<HBoxContainer>("HBoxContainer");
		_moneyText = GetNode<Label>("MoneyText");
		_dayText = GetNode<Label>("DayText");
		_nextDayButton = GetNode<Button>("NextDayButton");

		foreach (var child in _toolsParentNode.GetChildren())
		{
			if (child is ToolButton toolButton)
			{
				_toolButtons.Add(toolButton);
			}
		}
		_nextDayButton.Pressed += OnNextDayButtonPressed;
		GameManager.Instance.OnSetPlayerTool += OnSetPlayerTool;
		GameManager.Instance.OnChangeMoney += OnChangeMoney;
		GameManager.Instance.OnNewDay += OnNewDay;
	}

	private void OnSetPlayerTool(Tools.Tool tool, CropData seed)
	{
		foreach (ToolButton button in _toolButtons)
		{
			if (button.Tool != tool || button.Seed != seed)
			{
				button.SelfModulate = Colors.White;
			}
			else
			{
				button.SelfModulate = Colors.LimeGreen;
			}
		}
	}

	private void OnChangeMoney(int money)
	{
		_moneyText.Text = "$" + money.ToString();
	}

	private void OnNewDay(int day)
	{
		_dayText.Text = "Day  " + day.ToString();
	}
	
	private void OnNextDayButtonPressed()
    {
		GameManager.Instance.SetNextDay();
    }
}
