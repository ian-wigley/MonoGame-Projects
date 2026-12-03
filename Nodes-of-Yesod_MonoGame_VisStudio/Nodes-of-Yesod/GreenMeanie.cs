using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(GreenMeanie), "GreenMeanie")]
public class GreenMeanie : BaseEnemy
{
    public GreenMeanie() : base(0, 0, 0, null)
    {
    }

    public GreenMeanie(float xPos, float yPos, float speedX, Texture2D sprite, List<Rectangle> platforms)
        : base(xPos, yPos, speedX, sprite)
    {
        this.platforms = platforms;
        CurrentFrameX = 0;
        CurrentFrameY = 4;
        SheetSize = 4;
        timeSinceLastFrame = 0;
        millisecondsPerFrame = 100;
        facingLeft = false;
    }

    public Rectangle GreenMeanieRect => new((int)position.X, (int)position.Y, 64, 69);
    
    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.Milliseconds;
        position.X += SpeedX;

        if (timeSinceLastFrame > millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            ++CurrentFrameX;
            if (CurrentFrameX >= SheetSize) CurrentFrameX = 0;
        }

        if (position.X > 750)
        {
            SpeedX *= -1;
            facingLeft = true;
        }

        foreach (var _ in platforms.Where(wallRects => !GreenMeanieRect.Intersects(wallRects)))
            if (SpeedX > 0)
            {
                position.X -= 5;
                SpeedX *= -1;
                facingLeft = true;
            }
            else
            {
                position.X += 5;
                SpeedX *= -1;
                facingLeft = false;
            }

        flip = facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
    }
}