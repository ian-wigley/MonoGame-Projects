using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Plant), "Plant")]
public class Plant : BaseEnemy
{
    public Plant() : base(0, 0, 0, null, null)
    {
    }

    public Plant(float xPos, float yPos, float speedX, Texture2D sprite, List<Rectangle> walls)
        : base(xPos, yPos, speedX, 1.0f, sprite, walls)
    {
        this.Sprite = sprite;
        CurrentFrameX = 2;
        CurrentFrameY = 9;
        SheetSize = 3;
        timeSinceLastFrame = 0;
    }

    public Rectangle PlantRect => new(CurrentFrameX * SpriteWidth, 9 * SpriteHeight, SpriteWidth, SpriteHeight);

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.Milliseconds;
        if (timeSinceLastFrame > 0.6)
        {
            timeSinceLastFrame = 0;
            CurrentFrameX++;
        }

        if (CurrentFrameX >= 6) CurrentFrameX = 0;
    }

    public new void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Sprite, new Vector2(CurrentFrameX, CurrentFrameY), PlantRect, Color.White);
    }
}