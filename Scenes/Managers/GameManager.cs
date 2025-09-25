using Godot;
using Godot.Collections;
using System;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public int Day = 0;
    public int Money = 0;

    [Signal] public delegate void OnNewDayEventHandler(int day);

    // public static void EmitOnNewDay(int day)
    // {
    //     Instance.EmitSignal(SignalName.OnNewDay,day);
    // }

    [Signal] public delegate void OnSetPlayerToolEventHandler(Tools.Tool tool, CropData seed);

    // public static void EmitOnSetPlayerTool(Tools.Tool tool,CropData seed)
    // {
    //     Instance.EmitSignal(SignalName.OnSetPlayerTool,(int)tool, seed);
    // }

    [Signal] public delegate void OnHarvestCropEventHandler(Crop crop);

    // public static void EmitOnHarvestCrop(Crop crop)
    // {
    //     Instance.EmitSignal(SignalName.OnHarvestCrop,crop);
    // }

    [Signal] public delegate void OnChangeSeedQuantityEventHandler(CropData cropData, int quantity);

    // public static void EmitOnChangeSeedQuantity(CropData cropData,int quantity)
    // {
    //     Instance.EmitSignal(SignalName.OnChangeSeedQuantity,cropData, quantity);
    // }

    [Signal] public delegate void OnChangeMoneyEventHandler(int money);

    // public static void EmitOnChangeMoney(int money)
    // {
    //     Instance.EmitSignal(SignalName.OnChangeMoney,money);
    // }

    public Array<CropData> AllCropData =
    [
        GD.Load<CropData>("res://Scenes/Data/Crop/tomato.tres"),
        GD.Load<CropData>("res://Scenes/Data/Crop/corn.tres"),
    ];

    public Dictionary<CropData, int> OwnedSeed = [];

    public override void _Ready()
    {
        Instance = this;
        GetTree().SceneChanged += OnChangeScene;
        if (GetTree().CurrentScene.Name == "Scene1")
        {
            OnChangeScene();
        }
    }

    private void OnChangeScene()
    {
        if (GetTree().CurrentScene.Name != "Scene1")
        {
            return;
        }
        foreach (var cs in AllCropData)
        {
            CallDeferred("GiveSeed", cs, 2);
        }

        CallDeferred("GiveMoney", 10);
        CallDeferred("SetNextDay");
    }

    public void SetNextDay()
    {
        Day += 1;
        Instance.EmitSignal(SignalName.OnNewDay, Day);
    }

    public void HarvestCrop(Crop crop)
    {
        GiveMoney(crop.CropData.SellPrice);
        Instance.EmitSignal(SignalName.OnHarvestCrop, crop);
        crop.QueueFree();
    }

    public void TryBuySeed(CropData cropData)
    {
        if (Money < cropData.SeedPrice)
        {
            return;
        }

        Money -= cropData.SeedPrice;
        OwnedSeed[cropData] += 1;
        Instance.EmitSignal(SignalName.OnChangeMoney, Money);
        Instance.EmitSignal(SignalName.OnChangeSeedQuantity, cropData, OwnedSeed[cropData]);
    }

    public void ConsumeSeed(CropData cropData)
    {
        OwnedSeed[cropData] -= 1;
        Instance.EmitSignal(SignalName.OnChangeSeedQuantity, cropData, OwnedSeed[cropData]);
    }

    public void GiveMoney(int amount)
    {
        Money += amount;
        Instance.EmitSignal(SignalName.OnChangeMoney, Money);
    }

    public void GiveSeed(CropData cropData, int amount)
    {
        if (OwnedSeed.ContainsKey(cropData))
        {
            OwnedSeed[cropData] += amount;
        }
        else
        {
            OwnedSeed[cropData] = amount;
        }

         Instance.EmitSignal(SignalName.OnChangeSeedQuantity,cropData,  OwnedSeed[cropData] );
    }

}
