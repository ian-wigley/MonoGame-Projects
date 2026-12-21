using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

public class Mole(
    Texture2D sprite,
    ResourceManager resourceManager
    )
{
    private const int SpriteHeight = 69;
    private const int SpriteWidth = 64;
    private const double MillisecondsPerFrame = 100;
    private double timeSinceLastFrame;
    private SpriteEffects flip = SpriteEffects.None;
    private int frame;

    private Rectangle MoleCollisionRect => new((int)MolePosX, (int)MolePosY, SpriteWidth, SpriteHeight);
    public bool Direction { get; set; }
    public float MolePosX { get; set; } = 200;
    public float MolePosY { get; set; } = 100;

    public List<Rectangle> EdibleWallRectangles { get; set; } = [];
    public List<EdibleWall> EdibleWalls { get; set; } = [];
    
    public void Update(GameTime gameTime, int screenCounter)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= MillisecondsPerFrame)
        {
            timeSinceLastFrame -= MillisecondsPerFrame;
            frame = frame % 8 + 1;
        }
        
        if (MolePosX < 0) MolePosX += 2;
        if (MolePosX > 750) MolePosX -= 2;
        if (MolePosY < 0) MolePosY += 2;
        if (MolePosY > 400) MolePosY -= 2;

        flip = Direction ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        if (EdibleWallRectangles.Count > 0) Collisions(screenCounter);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(sprite, new Vector2(MolePosX, MolePosY),
            new Rectangle(frame * SpriteWidth,
                12 * SpriteHeight,
                SpriteWidth, SpriteHeight), Color.White, 0, Vector2.Zero, 1.0f, flip, 0);
    }

    private void Collisions(int screenCounter)
    {
        foreach (var wall in EdibleWalls.Where(wall => MoleCollisionRect.Intersects(wall.Rect)))
        {
            foreach (var id in wall.TileIds)
            {
                resourceManager.Screens[screenCounter].EdibleWall = [];
                resourceManager.Screens[screenCounter].Tiles[id].Drawable = false;
            }

            foreach (var id in wall.OtherTiles)
            {
                resourceManager.Screens[wall.OtherScreen].EdibleWall = [];
                resourceManager.Screens[wall.OtherScreen].Tiles[id].Drawable = false;
            }
        }
    }
}