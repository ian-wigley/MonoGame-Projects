using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

public class BlueThingy : BaseEnemy
{
    public BlueThingy(float xPos, float yPos, float speedX, float speedY, Texture2D sprite,
        List<Rectangle> walls, List<Rectangle> platforms)
        : base(xPos, yPos, speedX, speedY, sprite, walls)
    {
        this.platforms = platforms;
        CurrentFrameX = 7;
        CurrentFrameY = 5;
        SheetSize = 7;
        timeSinceLastFrame = 0;
        millisecondsPerFrame = 100;
    }

    public Rectangle BlueThingyRect => new((int)PositionX + 20, (int)PositionY + 40, 20, 30);
    private Rectangle Bounds => new((int)position.X, (int)position.Y, SpriteWidth, SpriteHeight);
    
    public override void Update(GameTime gameTime)
    {
        var dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        ++CurrentFrameX;
        if (CurrentFrameX == 9 && CurrentFrameY == 5)
        {
            CurrentFrameX = 12;
            CurrentFrameY = 3;
        }
        else if (CurrentFrameX >= SheetSize + 12)
        {
            CurrentFrameX = 12;
        }
        
        
        // ---- Horizontal ----
        position.X += velocity.X * dt;
        foreach (var wall in platforms.Where(wall => Bounds.Intersects(wall)))
        {
            // moving right, hit wall's left side
            if (velocity.X > 0)
                position.X = wall.Left - SpriteWidth;
            // moving left, hit wall's right side
            else
                position.X = wall.Right;

            velocity.X = -velocity.X;
        }
        
        // ---- Vertical ----
        position.Y += velocity.Y * dt;
        foreach (var wall in platforms.Where(wall => Bounds.Intersects(wall)))
        {
            // moving down, hit top of obstacle
            if (velocity.Y > 0)
                position.Y = wall.Top - SpriteHeight;
            // moving up, hit underside of obstacle
            else
                position.Y = wall.Bottom;

            velocity.Y = -velocity.Y;
        }

        // Screen top/bottom (and sides, just in case ...)
        if (position.Y < screen.Top)
        {
            position.Y = screen.Top;
            velocity.Y = -velocity.Y;
        }
        else if (position.Y + SpriteHeight > screen.Bottom)
        {
            position.Y = screen.Bottom - SpriteHeight;
            velocity.Y = -velocity.Y;
        }

        if (position.X < screen.Left)
        {
            position.X = screen.Left;
            velocity.X = -velocity.X;
        }
        else if (position.X + SpriteWidth > screen.Right)
        {
            position.X = screen.Right - SpriteWidth;
            velocity.X = -velocity.X;
        }
    }
    
    public override void DrawBlueThing(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Sprite, position,
            new Rectangle(CurrentFrameX * frameSize.X,
                CurrentFrameY * frameSize.Y,
                frameSize.X, frameSize.Y), Color.White, 0,
            Vector2.Zero, 1.0f, flip, 0);
    }
    
}