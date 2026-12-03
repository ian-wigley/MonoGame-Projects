using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Alf), "Alf")]
public class Alf : BaseEnemy
{
    private bool turning;

    public Alf() : base(0, 0, 0, null)
    {
    }

    public Alf(float xPos, float yPos, float speedX, Texture2D sprite)
        : base(xPos, yPos, speedX, sprite)
    {
        CurrentFrameX = 0;
        CurrentFrameY = 3;
        SheetSize = 8;
        timeSinceLastFrame = 0;
        millisecondsPerFrame = 100;
    }

  public Rectangle AlfRect => new((int)position.X, (int)position.Y, 64, 69);

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.Milliseconds;
        position.X += speed;

        if (timeSinceLastFrame > millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;

            ++CurrentFrameX;
            if ((CurrentFrameX >= SheetSize && !turning) || (turning && CurrentFrameX >= SheetSize + 3))
                CurrentFrameX = 0;
        }

        foreach (var _ in platforms.Where(wallRects => AlfRect.Intersects(wallRects)))
            if (speed > 0)
            {
                Turning();
                turning = false;
                position.X -= 5;
                speed = -1;
                facingLeft = true;
            }
            else
            {
                Turning();
                turning = false;
                position.X += 5;
                speed = 1;
                facingLeft = false;
            }

        flip = facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
    }

    private void Turning()
    {
        turning = true;
        speed = 0;
        CurrentFrameX = 9;

        while (CurrentFrameX < SheetSize + 3) CurrentFrameX++;
    }
}