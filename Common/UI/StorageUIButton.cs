using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace MagicStorageLite.Common.UI;

internal sealed class StorageUIButton : UIElement
{
    private string label;
    private readonly Action action;
    public StorageUIButton(string label, Action action) { this.label = label; this.action = action; }
    public void SetLabel(string value) => label = value ?? string.Empty;
    public override void LeftClick(UIMouseEvent evt) { base.LeftClick(evt); action?.Invoke(); }
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (ContainsPoint(Main.MouseScreen)) Main.LocalPlayer.mouseInterface = true;
    }
    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        CalculatedStyle d = GetDimensions();
        bool hover = ContainsPoint(Main.MouseScreen);
        spriteBatch.Draw(TextureAssets.MagicPixel.Value, d.ToRectangle(), hover ? new Color(80, 110, 150) : new Color(45, 55, 72));
        Utils.DrawBorderStringFourWay(spriteBatch, FontAssets.MouseText.Value, label,
            d.X + 6f, d.Y + 5f, Color.White, Color.Black, Vector2.Zero, 0.72f);
    }
}

internal sealed class StorageUIImageButton : UIImageButton
{
    private readonly string tooltip;
    public StorageUIImageButton(string assetName, string tooltip, Action action)
        : base(ModContent.Request<Texture2D>("MagicStorageLite/Assets/Original/UI/" + assetName))
    {
        this.tooltip = tooltip;
        OnLeftClick += (evt, element) => action?.Invoke();
    }
    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        if (IsMouseHovering && !string.IsNullOrEmpty(tooltip)) UICommon.TooltipMouseText(tooltip);
    }
}
