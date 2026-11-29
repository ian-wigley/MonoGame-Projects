using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

public class Tiled
{
    private const int MWidth = 62;
    private const int MHeight = 48;
    private const int MTileTextureTotalWidth = 1182;

    public Tiled(int value, int x, int y)
    {
        Value = value;
        X = x;
        Y = y;
        TextureX = value * MWidth % MTileTextureTotalWidth;
        TextureY = value switch
        {
            >= 19 and < 38 => MHeight,
            >= 38 and < 57 => MHeight * 2,
            >= 57 and < 76 => MHeight * 3,
            _ => 0
        };
    }

    public int X { get; }
    public int Y { get; }
    public int TextureX { get; }
    public int TextureY { get; }
    public int Value { get; private set; }

    public Rectangle TileRect => new(X, Y, MWidth, MHeight);

    public Rectangle TileTexture => new(TextureX, TextureY, MWidth, MHeight);
}