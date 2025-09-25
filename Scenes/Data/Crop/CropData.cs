using Godot;
using Godot.Collections;
using System;

public partial class CropData : Resource
{
    [Export] public Array<Texture2D> GrowthSprites;
    [Export] public int DaysToGrow;
    [Export] public int SeedPrice;
    [Export] public int SellPrice;
}
