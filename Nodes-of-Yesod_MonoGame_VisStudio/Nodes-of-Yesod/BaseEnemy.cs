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


    // protected Vector2 position = new(220f, 40f);
    // new Vector2(-120f, 90f) pixels per second movement
    private Vector2 velocity = new(-120f, 90f);
    private Rectangle screen = new(0, 0, 800, 600 - SpriteHeight);
    private SpriteEffects flip = SpriteEffects.None;
    protected bool facingLeft = false;

    protected Point frameSize;
    protected const double millisecondsPerFrame = 100;
    protected double timeSinceLastFrame;
    public List<Rectangle> platforms { get; set; } = [];
    public List<EdibleWallData> edibleWalls { get; set; } = [];

    protected BaseEnemy(float posX, float posY, float speed, Texture2D sprite)
    {
        position = new Vector2(posX, posY);
        SpeedX = speed;
        Sprite = sprite;
        frameSize = new Point(SpriteWidth, SpriteHeight);
        CurrentFrameX = 4;
        CurrentFrameY = 4;
        SheetSize = 4;
    }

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

    public Texture2D Sprite { get; set; }

    protected Vector2 position;

    public float X
    {
        get => position.X;
        set => position.X = value;
    }

    public float Y
    {
        get => position.Y;
        set => position.Y = value;
    }

    public float Speed { get; set; }

    protected float SpeedX { get; set; }
    protected float SpeedY { get; set; }
    protected int CurrentFrameX { get; set; }
    protected int CurrentFrameY { get; set; }
    protected int SheetSize { get; init; }

    public abstract void Update(GameTime gameTime);
    private Rectangle Bounds => new((int)position.X, (int)position.Y, SpriteWidth, SpriteHeight);
    protected Rectangle EnemyRect => new((int)position.X, (int)position.Y, 64, 69);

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

    protected void WalkingEnemyUpdate(float dt)
    {
        position += new Vector2(Speed * dt, 0);

        if (position.X is < 0 or > 750)
        {
            Speed *= -1;
            facingLeft = !facingLeft;
        }
        //
        // // foreach (var _ in platforms.Where(wallRects => !EnemyRect.Intersects(wallRects)))
        // //     if (SpeedX > 0)
        // //     {
        // //         position.X -= 5;
        // //         SpeedX *= -1;
        // //         facingLeft = true;
        // //     }
        // //     else
        // //     {
        // //         position.X += 5;
        // //         SpeedX *= -1;
        // //         facingLeft = false;
        // //     }

        flip = facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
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