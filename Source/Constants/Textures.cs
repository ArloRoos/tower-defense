using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoEngine.Rendering.Textures;

namespace TowerDefenseGame.Constants;

/// <summary>
/// The <c>Textures</c> class defines a collection of static name constants used
/// for identifying textures.
/// </summary>
public static class Textures
{
    public static TextureProfile MISSING => TextureProfile.Create("missing-texture");
    public static TextureProfile TRUCK_KUN => TextureProfile.Create("truck-kun");
}
