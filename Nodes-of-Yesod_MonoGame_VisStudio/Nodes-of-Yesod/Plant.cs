using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Plant), "Plant")]
public class Plant : BaseEnemy
{
    public Plant() : base(0, 0, 0,null)
    {
        CurrentFrameX = 0; //12;
        CurrentFrameY = 14;//6;
        SheetSize = 8;//
    }

    private Rectangle PlantRect => new(CurrentFrameX * SpriteWidth, 9 * SpriteHeight, SpriteWidth, SpriteHeight);

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            CurrentFrameX = CurrentFrameX % SheetSize + 1;
            // CurrentFrameX++;
            // if (CurrentFrameX >= 18) CurrentFrameX = 12;
        }
    }

    public new void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Sprite, new Vector2(CurrentFrameX, CurrentFrameY), PlantRect, Color.White);
    }
}