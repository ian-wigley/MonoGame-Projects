using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

public class Screen
{
    public List<TileData> Tiles { get; set; } = [new()];
    public List<Rectangle> RectangleList { get; set; } = [];
    public List<BaseEnemy> Enemies { get; set; } = [];
    public List<EdibleWall> EdibleWall { get; set; } = [new()];
}

public class TileData
{
    public bool Drawable { get; set; } = true;
    public int Sx { get; set; }
    public int Sy { get; set; }
    public int Sw { get; set; }
    public int Sh { get; set; }
    public int Dx { get; set; }
    public int Dy { get; set; }
    public int Dw { get; set; }
    public int Dh { get; set; }

    [JsonIgnore] public Rectangle TileDestination => new(Dx, Dy, Dw, Dh);
    [JsonIgnore] public Rectangle TileSource => new(Sx, Sy, Sw, Sh);
}

public class EdibleWall
{
    public Rectangle Rect { get; init; }
    public List<int> TileIds { get; init; } = [];
    public int OtherScreen { get; init; }
    public List<int> OtherTiles { get; init; } = [];
}