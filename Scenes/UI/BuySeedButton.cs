using Godot;
using System;

public partial class BuySeedButton : BaseButton
{
    [Export] private CropData _cropData;

    private Label _priceText;
    private TextureRect _icon;

    public override void _Ready()
    {
        _priceText = GetNode<Label>("PriceLabel");
        _icon = GetNode<TextureRect>("IconTexture");

        Pressed += OnPressed;

        if (_cropData == null)
        {
            return;
        }

        _priceText.Text = "$ " + _cropData.SeedPrice.ToString();
        _icon.Texture = _cropData.GrowthSprites[_cropData.GrowthSprites.Count - 1];
    }

    private void OnPressed()
    {
        GameManager.Instance.TryBuySeed(_cropData);
    }

}
