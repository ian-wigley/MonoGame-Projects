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

    public void Update(GameTime gameTime,int tempY, bool jumpRight, 
        //ref bool belowMoon, Direction facingDirection,
        ref bool belowMoon, ref bool trip,
        ref int screenCounter, ref int alchiem, ref int column, 
        ref bool screenChange)
    {
        // mTrip = trip;
        // this.belowScreenCounter = belowScreenCounter;
        // UpdateSommerSaultJump(gameTime,jumpRight, facingDirection);
        UpdateSommerSaultJump(gameTime,jumpRight, trip);

        Collisions(ref belowMoon, ref screenCounter, ref alchiem, ref trip, ref column, ref screenChange);
        //Collisions(ref belowMoon, ref screenCounter, ref alchiem, ref facingDirection, ref column, ref screenChange);
        
        flip = FacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

        if (!Jumping) return;
        Y -= 5;
        if (tempY - Y >= 70) Jumping = false;
    }

    // private void UpdateSommerSaultJump(GameTime gameTime, bool jumpRight, Direction facingDirection)
    private void UpdateSommerSaultJump(GameTime gameTime, bool jumpRight, bool trip)
    {
        if (!SomerSaultJump) return;
        if (jumpRight)
            X += 2;
        else
            X -= 2;
        switch (somerSaultFrame)
        {
            // case < 8 when facingDirection == Direction.FaceRight://mTrip:
            case < 8 when trip://mTrip:
                Y -= 10;
                break;
            // case >= 8 and < 16 when facingDirection == Direction.FaceLeft://mTrip:
            case >= 8 and < 16 when trip://mTrip:
                Y += 10;
                break;
        }

        // timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        // while (timeSinceLastFrame >= millisecondsPerFrame)
        // {
        //     timeSinceLastFrame -= millisecondsPerFrame;
        //     somerSaultFrame++;
        //     summerSaultRect =
        //         new Rectangle(somerSaultFrame * SpriteWidth, 1 * SpriteHeight, SpriteWidth, SpriteHeight);
        // }
        //
        // if (somerSaultFrame < 16) return;
        // somerSaultFrame = 0;
        // SomerSaultJump = false;

        animTimer += ElapsedSecs;
        if (animTimer > 0.2)
        {
            animTimer = 0;
            somerSaultFrame++;
        }
        
        summerSaultRect =
            new Rectangle(somerSaultFrame * SpriteWidth, 1 * SpriteHeight, SpriteWidth, SpriteHeight);
        
        if (somerSaultFrame >= 16)
        {
            somerSaultFrame = 0;
            SomerSaultJump = false;
        }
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

    private void Collisions(
        ref bool belowMoonSurface, 
        ref int screenCounter, 
        ref int alchiem,
        ref bool trip,
        // ref Direction direction,
        ref int column,
        ref bool screenChange)
    {
        if (!belowMoonSurface && (CharlieRect.Intersects(ColTileRect0) || CharlieRect.Intersects(ColTileRect1)))
        {
            screenCounter += 16;
            belowMoonSurface = true;
            Falling = true;
            Y = 10;
            column += 16;
            screenChange = true;
        }

        if (!belowMoonSurface) return;
        if (Falling && !SomerSaultJump)
        {
            foreach (var _ in plats.Where(platforms => CharlieRect.Intersects(platforms) &&
                                                       (CharlieRect.Bottom == platforms.Top ||
                                                        CharlieRect.Bottom == platforms.Top + 1 ||
                                                        CharlieRect.Bottom == platforms.Top + 2 ||
                                                        CharlieRect.Bottom == platforms.Top + 3)))
            {
                Falling = false;
                break;
            }

            if (rects.Any(floor => CharlieRect.Intersects(floor)))
            {
                Falling = false;
                Walking = true;
                Y = 366;
            }
        }

        // Check to see if Charlie hits a ledge when somersault jumping
        // if (SomerSaultJump && mTrip && plats.Count > 0)
        if (SomerSaultJump && plats.Count > 0)
            foreach (var platforms in plats)
                if (CharlieRect.Intersects(platforms))
                {
                    var charBottom = platforms.Top - CharlieRect.Height;
                    if (CharlieRect.Top <= platforms.Top) Y = charBottom - 5;

                    if (CharlieRect.Top >= platforms.Bottom - 15 || CharlieRect.Top >= platforms.Bottom - 5)
                    {
                        Y += 1;
                        Jumping = false;
                        Falling = true;
                        // mTrip = false;
                        trip = false;
                    }
                }

        // Check to see if Charlie is jumping and hits a ledge from underneath
        if (Jumping && plats.Count > 0)
            foreach (var platforms in plats)
                if (CharlieRect.Intersects(platforms) && CharlieRect.Top >= platforms.Bottom - 16 &&
                    CharlieRect.Top <= platforms.Bottom - 10)
                {
                    Y += 2;
                    Jumping = false;
                    break;
                }

        // Check to see if Charlie has walked over a gap in the floor
        if (!Falling && !Walking && !SomerSaultJump)
        {
            var platformCount = plats.Count;
            var checkCounter = 0;
            foreach (var platforms in plats)
                if (!CharlieRect.Intersects(platforms))
                    checkCounter++;

            if (checkCounter == platformCount) Falling = true;
        }

        if (Walking)
        {
            var floorCount = rects.Count;
            var checkCounter = 0;
            foreach (var floor in rects)
                if (!CharlieRect.Intersects(floor))
                    checkCounter++;

            if (checkCounter == floorCount) Falling = true;
        }

        // Check to see if Charlie walks into the walls
        if (walls.Count > 0)
            foreach (var wallRects in walls)
                if (CharlieRect.Intersects(wallRects))
                {
                    if (FacingLeft)
                    {
                        X = wallRects.Right - 19;
                        break;
                    }

                    X = 680;
                    break;
                }

        // if (mEdibleWalls.Count > 0)
        //     foreach (var edible in mEdibleWalls)
        //         if (edible.IsEmpty && X < 50)
        //         {
        //             if (screenCounter > 0)
        //             {
        //                 screenCounter -= 1;
        //                 belowScreenCounter -= 1;
        //                 X = 740;
        //             }
        //             else
        //             {
        //                 screenCounter = 15;
        //                 belowScreenCounter = 15;
        //                 X = 740;
        //             }
        //         }
        //         else if (CharlieRect.Intersects(edible))
        //         {
        //             if (FacingLeft)
        //             {
        //                 X = edible.Right - 19;
        //                 break;
        //             }
        //
        //             X = 680;
        //             break;
        //         }

        // if (mRoof.Count > 0)
        //     foreach (var roof in mRoof)
        //         if (CharlieRect.Intersects(roof))
        //         {
        //             Y += 5;
        //             Jumping = false;
        //         }

        // if (mAlchiems.Count > 0)
        //     foreach (var alchiems in mAlchiems)
        //         if (CharlieRect.Intersects(alchiems))
        //         {
        //             var span = this.belowScreenCounter * 10;
        //             for (var i = span; i < span + 13; i++)
        //             for (var j = 1; j < 10; j++)
        //                 if (toTheUnderground[i, j] == 22)
        //                 {
        //                     // replace the alchiems with space
        //                     toTheUnderground[i, j] = 4;
        //                     alchiem += 1;
        //                 }
        //         }
    }
}