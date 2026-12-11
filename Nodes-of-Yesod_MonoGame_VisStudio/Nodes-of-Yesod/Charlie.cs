using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

public class Charlie(
    int x,
    int y,
    int lives,
    Texture2D gameSprites,
    Texture2D collisionRect,
    List<Rectangle> walls,
    List<Rectangle> rects,
    List<Rectangle> plats,
    List<Rectangle> mEdibleWalls,
    List<Rectangle> mAlchiems,
    List<Rectangle> mRoof,
    int[,] toTheUnderground)
{
    private const double ElapsedSecs = 0.1f;
    private const int SpriteHeight = 69;
    private const int SpriteWidth = 64;

    private double animTimer;

    private const double millisecondsPerFrame = 100;
    private double timeSinceLastFrame;

    // private int belowScreenCounter;
    // private Texture2D mCollisionRectangle = collisionRect;

    private SpriteEffects flip = SpriteEffects.None;

    // private bool mTrip;
    private Direction direction;
    private int somerSaultFrame;
    private Rectangle summerSaultRect;
    private Rectangle CharlieRect => new(X + 20, Y, 30, 69);
    public Rectangle ColTileRect0 { get; set; }
    public Rectangle ColTileRect1 { get; set; }
    public bool SomerSaultJump { get; set; }
    public bool Jumping { get; set; }
    public bool Falling { get; set; }
    public bool FacingLeft { get; set; }
    public bool Walking { get; set; }
    public int X { get; set; } = x;
    public int Y { get; set; } = y;
    public int Lives { get; } = lives;

    private const int MoveSpeed = 2;
    private const int FallSpeed = 2;
    private const int JumpSpeed = 2;

    public void Update(GameTime gameTime, int tempY, bool jumpRight,
        //ref bool belowMoon, Direction facingDirection,
        ref bool belowMoon, ref bool trip,
        ref int screenCounter, ref int alchiem, 
        ref int column,
        ref bool screenChange)
    {
        UpdateSommerSaultJump(gameTime, jumpRight, trip);
        Collisions(ref belowMoon, ref screenCounter, ref column, ref trip, out screenChange);
        flip = FacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        if (!Jumping) return;
        Y -= 5;
        if (tempY - Y >= 70) Jumping = false;
    }

    private void UpdateSommerSaultJump(GameTime gameTime, bool jumpRight, bool trip)
    {
        if (!SomerSaultJump) return;
        if (jumpRight)
            X += 2;
        else
            X -= 2;
        switch (somerSaultFrame)
        {
            case < 8 when trip:
                Y -= 10;
                break;
            case >= 8 and < 16 when trip:
                Y += 10;
                break;
        }

        animTimer += ElapsedSecs;
        if (animTimer > 0.2)
        {
            animTimer = 0;
            somerSaultFrame++;
        }

        summerSaultRect =
            new Rectangle(somerSaultFrame * SpriteWidth, 1 * SpriteHeight, SpriteWidth, SpriteHeight);

        if (somerSaultFrame < 16) return;
        somerSaultFrame = 0;
        SomerSaultJump = false;
    }

    public void Draw(SpriteBatch spriteBatch, Rectangle gameSpritesRect)
    {
        //Debugging Image
        //spriteBatch.Draw(mCollisionRectangle, new Vector2(mXPosition + 20, mYPosition), Color.White);
        spriteBatch.Draw(gameSprites, new Vector2(X, Y), !SomerSaultJump ? gameSpritesRect : summerSaultRect,
            Color.White, 0,
            Vector2.Zero,
            1.0f, flip, 0);
    }

    //             
    //             // // if (mEdibleWalls.Count > 0)
    //             // //     foreach (var edible in mEdibleWalls)
    //             // //         if (edible.IsEmpty && X < 50)
    //             // //         {
    //             // //             if (screenCounter > 0)
    //             // //             {
    //             // //                 screenCounter -= 1;
    //             // //                 belowScreenCounter -= 1;
    //             // //                 X = 740;
    //             // //             }
    //             // //             else
    //             // //             {
    //             // //                 screenCounter = 15;
    //             // //                 belowScreenCounter = 15;
    //             // //                 X = 740;
    //             // //             }
    //             // //         }
    //             // //         else if (CharlieRect.Intersects(edible))
    //             // //         {
    //             // //             if (FacingLeft)
    //             // //             {
    //             // //                 X = edible.Right - 19;
    //             // //                 break;
    //             // //             }
    //             // //
    //             // //             X = 680;
    //             // //             break;
    //             // //         }
    //             //
    //             // // if (mRoof.Count > 0)
    //             // //     foreach (var roof in mRoof)
    //             // //         if (CharlieRect.Intersects(roof))
    //             // //         {
    //             // //             Y += 5;
    //             // //             Jumping = false;
    //             // //         }
    //             //
    //             // // if (mAlchiems.Count > 0)
    //             // //     foreach (var alchiems in mAlchiems)
    //             // //         if (CharlieRect.Intersects(alchiems))
    //             // //         {
    //             // //             var span = this.belowScreenCounter * 10;
    //             // //             for (var i = span; i < span + 13; i++)
    //             // //             for (var j = 1; j < 10; j++)
    //             // //                 if (toTheUnderground[i, j] == 22)
    //             // //                 {
    //             // //                     // replace the alchiems with space
    //             // //                     toTheUnderground[i, j] = 4;
    //             // //                     alchiem += 1;
    //             // //                 }
    //             // //         }
    //             break;
    //     }
    // }


    private void Collisions(ref bool belowMoonSurface, ref int screenCounter,
        ref int column, ref bool trip, out bool screenChange)
    {
        screenChange = false;

        if (!belowMoonSurface)
        {
            screenChange = CheckPlanetSurfaceCollisions(ref belowMoonSurface, ref screenCounter, ref column);
            return;
        }

        // Horizontal first, then vertical
        ResolveWalls();
        ResolveFromBelow(ref trip); // heads hitting undersides of ledges
        ResolveLanding(); // feet landing on ledges / floor
        UpdateGrounded(); // walked off an edge?
    }

    private bool CheckPlanetSurfaceCollisions(ref bool belowMoonSurface, ref int screenCounter, ref int column)
    {
        if (!CharlieRect.Intersects(ColTileRect0) && !CharlieRect.Intersects(ColTileRect1))
            return false;

        screenCounter += 16;
        column += 16;
        belowMoonSurface = true;
        Falling = true;
        Y = 10;
        return true;
    }

    private void ResolveWalls()
    {
        foreach (var wall in walls)
        {
            if (!CharlieRect.Intersects(wall)) continue;
            var fromLeft = CharlieRect.Right - wall.Left;
            var fromRight = wall.Right - CharlieRect.Left;
            if (fromLeft < fromRight) X -= fromLeft;
            else X += fromRight;
        }
    }

    private void ResolveFromBelow(ref bool trip)
    {
        if (!Jumping && !SomerSaultJump) return;

        foreach (var depth in from p in plats
                 where CharlieRect.Intersects(p)
                 select p.Bottom - CharlieRect.Top
                 into depth
                 where depth <= JumpSpeed + 1
                 select depth)
        {
            Y += depth;
            Jumping = false;
            Falling = true;
            trip = false;
            return;
        }
    }

    private void ResolveLanding()
    {
        if (!Falling && !SomerSaultJump) return;

        foreach (var depth in from p in plats
                 where CharlieRect.Intersects(p)
                 select CharlieRect.Bottom - p.Top
                 into depth
                 where depth <= FallSpeed + 1
                 select depth)
        {
            Y -= depth;
            if (!SomerSaultJump) Falling = false;
            return;
        }

        if (!Falling) return;

        foreach (var floor in rects.Where(floor => CharlieRect.Intersects(floor)))
        {
            Y -= CharlieRect.Bottom - floor.Top;
            Falling = false;
            Walking = true;
            return;
        }
    }

    private void UpdateGrounded()
    {
        if (Falling || Jumping || SomerSaultJump) return;
        var feet = new Rectangle(CharlieRect.X, CharlieRect.Bottom, CharlieRect.Width, 1);
        if (plats.Any(p => feet.Intersects(p)))
        {
            return;
        }

        if (rects.Any(f => feet.Intersects(f)))
        {
            return;
        }

        Falling = true;
        Walking = false;
    }
}