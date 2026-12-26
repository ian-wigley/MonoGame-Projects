//////////////////////////////////////////////////////////
//                                                      //
//       Nodes of Yesod - Written by Ian Wigley         //
//           Monogame re-write Nov 2020                 //
//    Static values removed & general code clean up     //
//                                                      //
//////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Nodes_of_Yesod;

public enum Direction {
    FaceLeft,
    FaceRight,
}


public class Yesod : Game
{
    private const double ElapsedSecs = 0.1f;
    private const int SpriteWidth = 64;
    private const int SpriteHeight = 69;
    private const float Hole0X = 300.0f;
    private const float Hole1X = 500.0f;
    private const float HolesY = 400.0f;
    private const double MillisecondsPerFrame = 100;
    private double timeSinceLastFrame;
    private TimeSpan elapsed = TimeSpan.Zero;
    
    // Alcheims
    private readonly List<Rectangle> alchiems = [];

    // Mole edible
    private readonly List<Rectangle> edibleWalls = [];
    
    private readonly List<BaseEnemy> enemies = [];

    private readonly GraphicsDeviceManager graphics;

    // Platforms & Ledges
    private readonly List<Rectangle> platform = [];

    // Floor textures
    private readonly List<Rectangle> rects = [];

    // Roof rocks
    private readonly List<Rectangle> roof = [];

    // Standard Walls
    private readonly List<Rectangle> walls = [];

    private int alchiem;

    private double animTimer;
    private bool belowMoonSurface;

    private Texture2D collisionTile;
    private Texture2D colly;

    private int currentFrame;
    private Earth earth;
    private SpriteFont font;
    private Texture2D frontScreen;
    private bool gameOn;

    private Texture2D gameSprites;

    private Rectangle gameSpritesRect;

    private ResourceManager resourceManager;
    private int heartBeatFrame = 8;
    private Rectangle heartBeatRect;
    private bool jumpRight;
    private Charlie charlie;
    private Mole mole;

    private bool moleManAlive;
    private KeyboardState oldState;
    private Texture2D panel;
    private Rocket rocket;
    private int screenCounter;
    private SpriteBatch spriteBatch;

    private int tempY;
    private Texture2D tiles;
    
    private bool trip;
    private Direction direction = Direction.FaceRight;
    
    private int row;
    private int column;
    private bool screenChange;
    
    
    public Yesod()
    {
        graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = false;
    }

    protected override void Initialize()
    {
        graphics.PreferredBackBufferWidth = 800;
        graphics.PreferredBackBufferHeight = 600;
        graphics.ApplyChanges();
        base.Initialize();
        oldState = Keyboard.GetState();
    }

    protected override async void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        gameSprites = Content.Load<Texture2D>("sprites");
        resourceManager = new ResourceManager(gameSprites, enemies);

        // Debugging Image
        var colRect = Content.Load<Texture2D>("charlieTile");
        collisionTile = Content.Load<Texture2D>("collisionTile");
        colly = Content.Load<Texture2D>("CollisionRectangle");
        
        panel = Content.Load<Texture2D>("panel");
        tiles = Content.Load<Texture2D>("tiles");
        frontScreen = Content.Load<Texture2D>("nodesStartScreen");
        font = Content.Load<SpriteFont>("font");

        charlie = new Charlie(150, 350, 3, gameSprites, colRect, walls, rects, platform, edibleWalls,
            alchiems, roof, resourceManager.LevelTiles);
        rocket = new Rocket(gameSprites);
        earth = new Earth(gameSprites);
        mole = new Mole(gameSprites, resourceManager);
        resourceManager.Mole = mole;
        await resourceManager.LoadJsonLevel();
    }

    private void ChangeScreen()
    {
        UpdateScreenCounter();

        if (belowMoonSurface)
        {
            rects.Clear();
            walls.Clear();
            platform.Clear();
            edibleWalls.Clear();
            alchiems.Clear();
            if (roof.Count > 0) roof.Clear();

            resourceManager.Screens[screenCounter].Tiles
                .ForEach(i => { platform.Add(i.TileDestination); });

            var collisionRects = new List<Rectangle>();
            resourceManager.Screens[screenCounter].RectangleList
                .ForEach(collisionRects.Add);

            resourceManager.ConfigureEnemies(screenCounter);            
            
        }
        // if (this.screen.name.includes("BelowMoon")) {
        //     this.walkingEnemies = this.screen.enemies;
        //     this.edibleWalls = this.screen.edibleWall;
        //     this.resourceManager.ConfigureEnemies(this.rects, this.walkingEnemies, this.edibleWalls);
        //     this.edibleWalls.forEach(ed => { this.rects.push(ed); });
        // }
        screenChange = false;
    }

    private void UpdateScreenCounter() {
        screenCounter = row + column;
    }
    
    protected override void Update(GameTime gameTime)
    {
        elapsed += gameTime.ElapsedGameTime;
        
        UpdateInput();
        UpdateHorizontalScreens();
        UpdateVerticalScreens();
        if (screenChange) {
            ChangeScreen();
        }
        
        gameSpritesRect = new Rectangle(currentFrame * SpriteWidth, 0, SpriteWidth, SpriteHeight);
        heartBeatRect = new Rectangle(heartBeatFrame * SpriteWidth, 16 * SpriteHeight, SpriteWidth, SpriteHeight);

        timeSinceLastFrame += gameTime.ElapsedGameTime.TotalMilliseconds;
        while (timeSinceLastFrame >= MillisecondsPerFrame)
        {
            timeSinceLastFrame -= MillisecondsPerFrame;
            heartBeatFrame = heartBeatFrame % 6 + 1;
        }

        switch (belowMoonSurface)
        {
            case false:
                earth.Update(gameTime);
                break;
            case true:
            {
                foreach (var en in enemies)
                    if (en is ChasingEnemy chaser)
                        chaser.Update(gameTime, new Vector2(charlie.X, charlie.Y));
                    else
                        en.Update(gameTime);
                break;
            }
        }

        if (moleManAlive) mole.Update(gameTime, screenCounter);

        charlie.Update(gameTime,tempY, jumpRight, ref belowMoonSurface, ref trip,
//        charlie.Update(gameTime,tempY, jumpRight, ref belowMoonSurface, direction, //  ref trip, 
            ref screenCounter, ref alchiem, ref column, ref screenChange);

        rocket.Update(gameTime);
        base.Update(gameTime);
    }

    private void UpdateHorizontalScreens()
    {
        if (charlie.X < 5) {
            if (row > 0) {
                row = (row - 1) % 15;
            }
            else {
                row = 15;
            }
            charlie.X = 680;
            screenChange = true;
        }

        if (charlie.X <= 750) return;
        if (row < 15) {
            row += 1;
        }
        else {
            row = 0;
        }
        charlie.X = 10;
        screenChange = true;
    }
    
    private void UpdateVerticalScreens()
    {
        if (!charlie.Falling) return;
        charlie.Y += 2;
        if (charlie.Y < 430 || charlie.Jumping) return;
        charlie.Y = 20;
        charlie.Walking = false;
        column += 16;
        //this.clearAll();
        screenChange = true;
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        spriteBatch.Begin();
        if (!gameOn)
        {
            spriteBatch.Draw(frontScreen, new Vector2(0, 0), Color.White);
            var textLocation = new Vector2(10, 10);
            spriteBatch.DrawString(font, "XNA NODES OF YESOD REMAKE ", textLocation + new Vector2(295.0f, 020.0f),
                Color.Yellow);
            spriteBatch.DrawString(font, "Start", textLocation + new Vector2(480.0f, 100.0f), Color.Yellow);
            spriteBatch.DrawString(font, "Instructions", textLocation + new Vector2(480.0f, 120.0f), Color.Yellow);
            spriteBatch.DrawString(font, "Define Keys ", textLocation + new Vector2(480.0f, 140.0f), Color.Yellow);
            spriteBatch.DrawString(font, "Exit", textLocation + new Vector2(480.0f, 160.0f), Color.Yellow);
            spriteBatch.DrawString(font, "Hit X to Start ", textLocation + new Vector2(480.0f, 240.0f), Color.Yellow);
        }

        else
        {
            resourceManager.Screens[screenCounter].Tiles.ForEach(i =>
            {
                if (i.Drawable)
                {
                    spriteBatch.Draw(
                        tiles,
                        i.TileDestination,
                        i.TileSource,
                        Color.White);
                }
            });

            switch (belowMoonSurface)
            {
                case false:
                {
                    earth.Draw(spriteBatch);
                    if (rocket.RocketScreen == screenCounter) rocket.Draw(spriteBatch);
                    if (resourceManager.HoleArray0[screenCounter, 0] == 0)
                    {
                        charlie.ColTileRect0 = new Rectangle(340, 400, 20, 18);
                        spriteBatch.Draw(collisionTile, new Vector2(Hole0X + 20.0f, HolesY + 15.0f), charlie.ColTileRect0,
                            Color.White);
                    }

                    if (resourceManager.HoleArray0[screenCounter, 0] != 0)
                        charlie.ColTileRect0 = new Rectangle(340, 0, 20, 18);

                    if (resourceManager.HoleArray1[screenCounter, 0] == 0)
                    {
                        charlie.ColTileRect1 = new Rectangle(540, 415, 20, 18);
                        spriteBatch.Draw(collisionTile, new Vector2(Hole1X + 20.0f, HolesY + 15.0f), charlie.ColTileRect1,
                            Color.White);
                    }

                    if (resourceManager.HoleArray1[screenCounter, 0] != 0)
                        charlie.ColTileRect1 = new Rectangle(340, 0, 20, 18);
                    break;
                }
                case true:
                {
                    foreach (var en in enemies)
                    {
                        {
                            en.Draw(spriteBatch);
                        }
                    }

#if DEBUG
                    var debugPlats = resourceManager.Screens[screenCounter].RectangleList;
                    foreach (var plat in debugPlats)
                    {
                        spriteBatch.Draw(colly, plat, Color.White);
                    }
#endif                    
                    
                    
                    break;
                }
            }

            if (moleManAlive) mole.Draw(spriteBatch);
            charlie.Draw(spriteBatch, gameSpritesRect);
            spriteBatch.DrawString(font, "Screen counter : " + screenCounter, new Vector2(0.0f, 15.0f), Color.White);

            spriteBatch.Draw(panel, new Vector2(30, 550), Color.White);
            spriteBatch.Draw(gameSprites, new Vector2(390.0f, 535.0f), heartBeatRect, Color.White);
            spriteBatch.DrawString(font, "" + alchiem, new Vector2(250.0f, 560.0f), Color.White);
            spriteBatch.DrawString(font, "" + charlie.Lives, new Vector2(395.0f, 560.0f), Color.White);
            spriteBatch.DrawString(font, GetTime(), new Vector2(645.0f, 560.0f), Color.White);
        }

        spriteBatch.End();
        base.Draw(gameTime);
    }
    
    private string GetTime() => elapsed.ToString(@"mm\:ss");
    
    
    private void ClearAll()
    {
        enemies.Clear();
        rects.Clear();
        walls.Clear();
        platform.Clear();
        edibleWalls.Clear();
        alchiems.Clear();
        if (roof.Count > 0) roof.Clear();
    }

    private void UpdateInput()
    {
        var gamePad = GamePad.GetState(PlayerIndex.One);
        var keyboard = Keyboard.GetState();

        if (gamePad.Buttons.Back == ButtonState.Pressed ||
            keyboard.IsKeyDown(Keys.Escape))
            Exit();
        
        if (!gameOn)
        {
            if (gamePad.Buttons.Back == ButtonState.Pressed ||
                keyboard.IsKeyDown(Keys.X))
                gameOn = true;
        }
        else
        {
            if (keyboard.IsKeyDown(Keys.M) && belowMoonSurface && !charlie.Falling && oldState.IsKeyUp(Keys.M))
            {
                mole.MolePosX = charlie.X;
                mole.MolePosY = charlie.Y;
                moleManAlive = !moleManAlive;
            }

            if (gamePad.DPad.Left == ButtonState.Pressed ||
                (keyboard.IsKeyDown(Keys.Left) && !charlie.Falling && !moleManAlive))
            {
                charlie.FacingLeft = true;
                charlie.X -= 2;
                animTimer += ElapsedSecs;
                if (animTimer > 0.6)
                {
                    animTimer = 0;
                    currentFrame++;
                }

                if (currentFrame >= 6) currentFrame = 0;
            }

            if (gamePad.DPad.Left == ButtonState.Pressed ||
                (keyboard.IsKeyDown(Keys.Left) && moleManAlive))
            {
                mole.Direction = true;
                mole.MolePosX -= 2;
            }

            if (gamePad.DPad.Right == ButtonState.Pressed ||
                (keyboard.IsKeyDown(Keys.Right) && !charlie.Falling && !moleManAlive))
            {
                charlie.X += 2;
                charlie.FacingLeft = false;

                animTimer += ElapsedSecs;
                if (animTimer > 0.6)
                {
                    animTimer = 0;
                    currentFrame++;
                }

                if (currentFrame >= 6) currentFrame = 0;
            }

            if (gamePad.DPad.Left == ButtonState.Pressed ||
                (keyboard.IsKeyDown(Keys.Right) && moleManAlive))
            {
                mole.Direction = false;
                mole.MolePosX += 2;
            }

            if (gamePad.DPad.Left == ButtonState.Pressed ||
                (keyboard.IsKeyDown(Keys.Down) && moleManAlive))
                mole.MolePosY += 2;

            if (gamePad.DPad.Left == ButtonState.Pressed ||
                (keyboard.IsKeyDown(Keys.Up) && moleManAlive))
                mole.MolePosY -= 2;

            if (keyboard.IsKeyDown(Keys.Right) && keyboard.IsKeyDown(Keys.LeftControl)
                                               && oldState.IsKeyUp(Keys.LeftControl) && !charlie.Falling)
            {
                charlie.Walking = false;
                charlie.SomerSaultJump = true;
                jumpRight = true;
                trip = true;
                direction = Direction.FaceRight;
            }

            if (keyboard.IsKeyDown(Keys.Left) && keyboard.IsKeyDown(Keys.LeftControl)
                                              && oldState.IsKeyUp(Keys.LeftControl) && !charlie.Falling)
            {
                charlie.Walking = false;
                charlie.SomerSaultJump = true;
                jumpRight = false;
                trip = true;
                direction = Direction.FaceLeft;
            }

            if (keyboard.IsKeyDown(Keys.F1))
            {
                charlie.Falling = false;
                charlie.Walking = false;
                belowMoonSurface = false;
                charlie.X = 100;
                charlie.Y = 350;
                screenCounter = 0;
                row = 0;
                column = 0;
                ClearAll();
            }

            if (keyboard.IsKeyDown(Keys.F2))
            {
                charlie.Falling = false;
                charlie.Walking = false;
                belowMoonSurface = true;
                charlie.X = 280;
                charlie.Y = 100;
                screenCounter = 246;//16
                row = 0;
                column = 230;//16;
                ClearAll();
            }

            if (keyboard.IsKeyDown(Keys.A) && oldState.IsKeyUp(Keys.A))
            {
                if (screenCounter > 0) { row -= 1; }
                screenChange = true;
                charlie.Falling = false;
            }

            if (keyboard.IsKeyDown(Keys.D) && oldState.IsKeyUp(Keys.D))
            {
                if (screenCounter < 256) { row += 1; }
                screenChange = true;
                charlie.Falling = false;
            }

            if (keyboard.IsKeyDown(Keys.W) && oldState.IsKeyUp(Keys.W))
            {
                if (!belowMoonSurface) return;
                if (column >= 16) { column -= 16; }
                screenChange = true;
                charlie.Falling = false;
            }

            if (keyboard.IsKeyDown(Keys.Z) && oldState.IsKeyUp(Keys.Z))
            {
                if (!belowMoonSurface) return;
                column = (column + 16) % 256;
                screenChange = true;
                charlie.Falling = false;
            }

            if (gamePad.Buttons.A == ButtonState.Pressed || (keyboard.IsKeyDown(Keys.LeftControl)
                                                             && oldState.IsKeyUp(Keys.LeftControl)
                                                             && belowMoonSurface 
                                                             && !charlie.Falling 
                                                             && !charlie.SomerSaultJump))
            {
                tempY = charlie.Y;
                charlie.Jumping = true;
            }

            oldState = keyboard;
        }
    }
}