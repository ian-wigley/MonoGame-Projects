using System.Collections.Generic;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

[JsonDerivedType(typeof(WhirlWind), "WhirlWind")]
internal class WhirlWind : BaseEnemy
{
    private readonly int mWhirlWindX;
    private readonly int mWhirlWindY;
    private int mWhirlWindFrame = 17;

    public WhirlWind() : base(0, 0, 0, null)
    {
        mWhirlWindX = 2;
        mWhirlWindY = 9;
        SheetSize = 3;
    }

    private Rectangle WhirlWindRect =>
        new(mWhirlWindFrame * SpriteWidth, 9 * SpriteHeight, SpriteWidth, SpriteHeight);

    public override void Update(GameTime gameTime)
    {
        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= millisecondsPerFrame)
        {
            timeSinceLastFrame -= millisecondsPerFrame;
            mWhirlWindFrame++;
            if (mWhirlWindFrame >= 6) mWhirlWindFrame = 0;
        }
    }

    public new void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Sprite, new Vector2(mWhirlWindX, mWhirlWindY), WhirlWindRect, Color.White);
    }
}