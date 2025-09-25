using Godot;
using System;
using System.Collections.Generic;

public partial class FarmController : Node2D
{
	public class TileInfo
	{
		public bool Tilled;
		public bool Watered;
		public Crop Crop;
	}

	public enum TileType
	{
		GRASS,
		TILLED,
		TILLED_WATERED
	}

	private TileMapLayer _farmTilemap;
	private AudioStreamPlayer _tillSound;
	private AudioStreamPlayer _waterSound;
	private AudioStreamPlayer _harvestSound;
	private AudioStreamPlayer _plantSeedSound;
	private Dictionary<Vector2I, TileInfo> _tileInfo = new();
	private PackedScene _cropScene = GD.Load<PackedScene>("res://Scenes/Scene1/Crop.tscn");

	private Dictionary<TileType, Vector2I> _tileAtlasCoords = new()
	{
		{TileType.GRASS,new Vector2I(0,0) },
		{TileType.TILLED,new Vector2I(1,0) },
		{TileType.TILLED_WATERED,new Vector2I(0,1) },
	};

	public override void _Ready()
	{
		_farmTilemap = GetNode<TileMapLayer>("Farm");
		_tillSound = GetNode<AudioStreamPlayer>("TillSound");
		_waterSound = GetNode<AudioStreamPlayer>("WaterSound");
		_harvestSound = GetNode<AudioStreamPlayer>("HarvestSound");
		_plantSeedSound = GetNode<AudioStreamPlayer>("PlantSeedSound");

		GameManager.Instance.OnNewDay += OnNewDay;
		GameManager.Instance.OnHarvestCrop += OnHarvestCrop;


		foreach (Vector2I cell in _farmTilemap.GetUsedCells())
		{
			_tileInfo[cell] = new TileInfo();
		}
	}

	private void OnNewDay(int day)
	{
		foreach (Vector2I item in _farmTilemap.GetUsedCells())
		{
			if (_tileInfo[item].Watered)
			{
				SetTileState(item, TileType.TILLED);
			}
			else if (_tileInfo[item].Tilled)
			{
				if (_tileInfo[item].Crop == null)
				{
					SetTileState(item, TileType.GRASS);
				}
			}
		}
	}

	private void OnHarvestCrop(Crop crop)
	{
		_tileInfo[crop.TileMapCoords].Crop = null;
		SetTileState(crop.TileMapCoords, TileType.TILLED);
	}

	public void TryTillTile(Vector2 playerPos)
	{
		Vector2I coords = _farmTilemap.LocalToMap(playerPos);
		if (_tileInfo[coords].Crop != null)
		{
			return;
		}
		if (_tileInfo[coords].Tilled)
		{
			return;
		}

		SetTileState(coords, TileType.TILLED);
		_tillSound.Play();
	}

	public void TryWaterTile(Vector2 playerPos)
	{
		Vector2I coords = _farmTilemap.LocalToMap(playerPos);
		if (!_tileInfo[coords].Tilled)
		{
			return;
		}

		SetTileState(coords, TileType.TILLED_WATERED);
		_waterSound.Play();
		if (_tileInfo[coords].Crop != null)
		{
			_tileInfo[coords].Crop.Watered = true;
		}
	}

	public void TrySeedTile(Vector2 playerPos, CropData cropData)
	{
		Vector2I coords = _farmTilemap.LocalToMap(playerPos);
		if (!_tileInfo[coords].Tilled)
		{
			return;
		}
		if (_tileInfo[coords].Crop != null)
		{
			return;
		}

		if (GameManager.Instance.OwnedSeed[cropData] <= 0)
		{
			return;
		}

		Crop crop = (Crop)_cropScene.Instantiate();
		AddChild(crop);
		crop.GlobalPosition = _farmTilemap.MapToLocal(coords);
		crop.SetCrop(cropData, IsTileWatered(coords), coords);

		_tileInfo[coords].Crop = crop;

		GameManager.Instance.ConsumeSeed(cropData);
		_plantSeedSound.Play();
	}

	public void TryHarvestTile(Vector2 playerPos)
	{
		Vector2I coords = _farmTilemap.LocalToMap(playerPos);

		if (_tileInfo[coords].Crop == null)
		{
			return;
		}

		if (!_tileInfo[coords].Crop.Harvestable)
		{
			return;
		}

		GameManager.Instance.HarvestCrop(_tileInfo[coords].Crop);

		_tileInfo[coords].Crop = null;
		_harvestSound.Play();
	}

	private bool IsTileWatered(Vector2 pos)
	{
		var coords = _farmTilemap.LocalToMap(pos);
		return _tileInfo[coords].Watered;
	}

	private void SetTileState(Vector2I coords, TileType tileType)
	{
		_farmTilemap.SetCell(coords, 0, _tileAtlasCoords[tileType]);

		switch (tileType)
		{
			case TileType.GRASS:
				_tileInfo[coords].Tilled = false;
				_tileInfo[coords].Watered = false;
				break;
			case TileType.TILLED:
				_tileInfo[coords].Tilled = true;
				_tileInfo[coords].Watered = false;
				break;
			case TileType.TILLED_WATERED:
				_tileInfo[coords].Tilled = true;
				_tileInfo[coords].Watered = true;
				break;
		}

	}

}
