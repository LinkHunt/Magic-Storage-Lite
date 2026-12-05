using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.UI;

namespace MagicStorageLite.Common.UI;

[Autoload(Side = ModSide.Client)]
public sealed class StorageUISystem : ModSystem
{
    private UserInterface userInterface;
    private StorageUIState state;

    public override void PostSetupContent()
    {
        userInterface = new UserInterface();
        state = new StorageUIState();
        state.Activate();
    }

    public void Open(Point16 heartPosition) => Open(heartPosition, default, false);

    public void Open(Point16 heartPosition, Point16 accessPosition, bool hasCraftingAccess = true)
    {
        if (state == null || userInterface == null) return;
        state.SetHeart(heartPosition, accessPosition, hasCraftingAccess);
        userInterface.SetState(state);
    }

    public void Close() => userInterface?.SetState(null);

    public override void UpdateUI(GameTime gameTime)
    {
        if (userInterface?.CurrentState != null) userInterface.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
        if (index < 0) return;
        layers.Insert(index, new LegacyGameInterfaceLayer("MagicStorageLite: UI", delegate
        {
            if (userInterface?.CurrentState != null) userInterface.Draw(Main.spriteBatch, new GameTime());
            return true;
        }, InterfaceScaleType.UI));
    }

    public override void Unload()
    {
        userInterface = null;
        state = null;
    }
}
