using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

// [JsonDerivedType(typeof(BlueThingy), "BlueThingy")]
// [JsonDerivedType(typeof(SpringBear), "SpringBear")]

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
    protected List<Rectangle> platforms;
    protected Rectangle rect;
    protected float speed;

    protected BaseEnemy()
    {
    }

    protected BaseEnemy(float posX, float posY, float speedX, float speedY, Texture2D sprite,
        List<Rectangle> walls)
    {
        PositionX = posX;
        PositionY = posY;
        SpeedX = speedX;
        SpeedY = speedY;
        Sprite = sprite;
        Walls = walls;
        frameSize = new Point(SpriteWidth, SpriteHeight);
        CurrentFrameX = 7;
        CurrentFrameY = 5;
        SheetSize = 4;
    }

    protected BaseEnemy(float posX, float posY, float speed, Texture2D sprite, List<Rectangle> walls)
    {
        PositionX = posX;
        PositionY = posY;
        SpeedX = speed;
        Sprite = sprite;
        Walls = walls;
        frameSize = new Point(64, 69);
        CurrentFrameX = 4;
        CurrentFrameY = 4;
        SheetSize = 4;
    }

    public Texture2D Sprite { get; set; }
    public List<Rectangle> Walls { get; set; }
    
    protected float PositionX { get; set; }
    protected float PositionY { get; set; }
    protected float SpeedX { get; set; }
    protected float SpeedY { get; set; }
    protected int CurrentFrameX { get; set; }
    protected int CurrentFrameY { get; set; }
    protected int SheetSize { get; init; }
    public abstract void Update(GameTime gameTime);

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Sprite, new Vector2(PositionX, PositionY),
            new Rectangle(CurrentFrameX * frameSize.X,
                CurrentFrameY * frameSize.Y,
                frameSize.X, frameSize.Y), Color.White, 0,
            Vector2.Zero, 1.0f, flip, 0);
    }

    public virtual void DrawBlueThing(SpriteBatch spriteBatch)
    {
    }

}