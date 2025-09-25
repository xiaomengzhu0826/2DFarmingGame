using Godot;
using System;

public partial class Crop : Node2D
{
	public CropData CropData;
	private int _daysUntilGrown;
	public bool Watered ;
	public bool Harvestable;
	public Vector2I TileMapCoords ;

	private Sprite2D _sprite2D;

	public void SetCrop(CropData contextCropData, bool contextWatered, Vector2I contextTilemapCoords)
	{
		CropData = contextCropData;
		Watered = contextWatered;
		TileMapCoords = contextTilemapCoords;

		_daysUntilGrown = CropData.DaysToGrow;
		_sprite2D.Texture = CropData.GrowthSprites[0];
	}

	public override void _Ready()
	{
		_sprite2D = GetNode<Sprite2D>("Sprite2D");
		GameManager.Instance.OnNewDay += OnNewDay;
	}

	private void OnNewDay(int day)
	{
		if (!Watered)
		{
			return;
		}
		Watered = false;
		if (_daysUntilGrown != 1)
		{
			_daysUntilGrown -= 1;
		}
		else
		{
			Harvestable = true;
		}

		int spriteCount = CropData.GrowthSprites.Count;
		float growthPercent = (CropData.DaysToGrow - _daysUntilGrown) / (float)CropData.DaysToGrow;
		int index = (int)Mathf.Floor(growthPercent * spriteCount);
		index = Mathf.Clamp(index, 0, spriteCount - 1);
		_sprite2D.Texture = CropData.GrowthSprites[index];
	}


}
