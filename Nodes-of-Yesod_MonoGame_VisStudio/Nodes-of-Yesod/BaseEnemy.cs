using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "name")]
[JsonDerivedType(typeof(Alf), "Alf")]
[JsonDerivedType(typeof(Bird), "Bird")]
[JsonDerivedType(typeof(Caterpillar), "Caterpillar")]
[JsonDerivedType(typeof(ChasingEnemy), "ChasingEnemy")]
[JsonDerivedType(typeof(CockRoach), "CockRoach")]
[JsonDerivedType(typeof(Fire), "Fire")]
[JsonDerivedType(typeof(Fish), "Fish")]
[JsonDerivedType(typeof(GreenMeanie), "GreenMeanie")]
[JsonDerivedType(typeof(Plant), "Plant")]
[JsonDerivedType(typeof(RedSpaceman), "RedSpaceman")]
[JsonDerivedType(typeof(TelePort), "TelePort")]
[JsonDerivedType(typeof(WhirlWind), "WhirlWind")]
[JsonDerivedType(typeof(WoodLouse), "WoodLouse")]
public abstract class BaseEnemy
{
    protected const int SpriteWidth = 64;
    protected const int SpriteHeight = 69;

    
    protected Vector2 position = new(220f, 40f);
    // new Vector2(-120f, 90f) pixels per second movement
    protected Vector2 velocity = new (-120f, 90f);
    protected Rectangle screen = new(0, 0, 800, 600 - SpriteHeight);
    
    protected bool facingLeft = false;
    protected SpriteEffects flip = SpriteEffects.None;
    protected Point frameSize;

    protected int millisecondsPerFrame;
    protected int timeSinceLastFrame;
    public List<Rectangle> platforms { get; set; } = [];
    protected Rectangle rect;
    protected float speed;

    protected BaseEnemy(float posX, float posY, float speedX, float speedY, Texture2D sprite)
    {
        position = new Vector2(posX, posY);
        SpeedX = speedX;
        SpeedY = speedY;
        Sprite = sprite;
        frameSize = new Point(SpriteWidth, SpriteHeight);
        CurrentFrameX = 7;
        CurrentFrameY = 5;
        SheetSize = 4;
    }

    protected BaseEnemy(float posX, float posY, float speed, Texture2D sprite)
    {
        position = new Vector2(posX, posY);
        SpeedX = speed;
        Sprite = sprite;
        frameSize = new Point(64, 69);
        CurrentFrameX = 4;
        CurrentFrameY = 4;
        SheetSize = 4;
    }

    public Texture2D Sprite { get; set; }
    
    protected float SpeedX { get; set; }
    protected float SpeedY { get; set; }
    protected int CurrentFrameX { get; set; }
    protected int CurrentFrameY { get; set; }
    protected int SheetSize { get; init; }
    public abstract void Update(GameTime gameTime);
    
    private Rectangle Bounds => new((int)position.X, (int)position.Y, SpriteWidth, SpriteHeight);

    protected void CollisionCheck(float dt)
    {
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
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Sprite, position,
            new Rectangle(CurrentFrameX * frameSize.X,
                CurrentFrameY * frameSize.Y,
                frameSize.X, frameSize.Y), Color.White, 0,
            Vector2.Zero, 1.0f, flip, 0);
    }
}