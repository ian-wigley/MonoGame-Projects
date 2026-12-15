using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(Fish), "Fish")]
public class Fish : BaseEnemy
{
    public Fish() : base(0, 0, 0, null)
    {
        CurrentFrameX = 0;
        CurrentFrameY = 9;
        SheetSize = 5;
        facingLeft = true;
    }
   
    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            CurrentFrameX = CurrentFrameX % SheetSize + 1;
        }
        WalkingEnemyUpdate((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}