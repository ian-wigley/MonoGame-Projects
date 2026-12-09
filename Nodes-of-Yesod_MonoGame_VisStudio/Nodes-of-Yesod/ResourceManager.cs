using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

public class ResourceManager(
    Texture2D gameSprites,
    List<BaseEnemy> enemies,
    // List<Rectangle> walls,
    List<Rectangle> plats)
{
    private static readonly Random Rand = new();
    public int[,] LevelTiles { get; } = new int[3181, 13];
    public List<Screen> Screens { get; } = [];
    public int[,] HoleArray0 { get; } =
    {
        { 0 }, { 2 }, { 2 }, { 0 }, { 2 }, { 2 }, { 2 }, { 2 }, { 2 }, { 2 }, { 2 }, { 2 }, { 2 }, { 0 }, { 2 }, { 2 }
    };

    public int[,] HoleArray1 { get; } =
    {
        { 0 }, { 2 }, { 2 }, { 2 }, { 0 }, { 2 }, { 2 }, { 2 }, { 0 }, { 2 }, { 0 }, { 2 }, { 2 }, { 2 }, { 2 }, { 2 }
    };

    public async Task LoadJsonLevel()
    {
        try
        {
            var path = Directory.GetCurrentDirectory() + @"\Levels\levels.json";
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { 
                    new RectangleConverter(), 
                    new EdibleWallConverter()
                }
            };
            
            // var json = """[{ "name": "Plant", "x": 300, "y": 100, "speed": 1 }]""";
            // var enemiess = JsonSerializer.Deserialize<List<BaseEnemy>>(json, options);
            // Console.WriteLine(enemiess![0].GetType().Name); // Plant
            // var p = new Plant { };
            // Console.WriteLine(JsonSerializer.Serialize<BaseEnemy>(p, options));
            
            
            var levels = await File.ReadAllTextAsync(path);
            var jsonLevels = JsonSerializer.Deserialize<List<Screen>>(levels, options);
            if (jsonLevels != null) Screens.AddRange(jsonLevels);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading levels.json: {ex.Message}");
        }
    }

    public void ConfigureEnemies(int screenCounter)
    {
        enemies.Clear();
        var jsonEnemies = Screens[screenCounter].Enemies;
        foreach (var en in jsonEnemies)
        {
            en.Sprite = gameSprites;
            // en.Walls = walls;
            en.platforms = Screens[screenCounter].RectangleList;
            enemies.Add(en);
        }
// plats = Tiles(in JSON)
// ???   = RectangleList(in JSON) is used for collision detection
#if DEBUG
        var debugPlats = Screens[screenCounter].RectangleList;
        enemies.Add(new SpringBear(Rand.Next(100, 180), Rand.Next(100, 400), 1.0f, 1.0f, 
            gameSprites, debugPlats));
        enemies.Add(new BlueThingy(Rand.Next(100, 400), Rand.Next(100, 400), 1.0f, 1.0f, 
            gameSprites, debugPlats));
#else
        for (var j = 0; j < 3; j++)
        {
            var floatingEnemies = Rand.Next(1, 6);
            switch (floatingEnemies)
            {
                case 1:
                    enemies.Add(new SpringBear(Rand.Next(100, 400), Rand.Next(100, 400), 1.0f, 1.0f, gamesprites,
                        walls, plats));
                    break;
                case 2:
                    enemies.Add(new BlueThingy(Rand.Next(100, 400), Rand.Next(100, 400), 1.0f, 1.0f, gamesprites,
                        walls, plats));
                    break;
                case 3:
                    enemies.Add(new ChasingEnemy(300.0f, 300.0f, 1.0f, 1.0f, gamesprites, walls));
                    break;
                case 4:
                    enemies.Add(new SpringBear(Rand.Next(100, 400), Rand.Next(100, 400), 1.0f, 1.0f, gamesprites,
                        walls, plats));
                    break;
                case 5:
                    enemies.Add(new BlueThingy(Rand.Next(100, 400), Rand.Next(100, 400), 1.0f, 1.0f, gamesprites,
                        walls, plats));
                    break;
                case 6:
                    enemies.Add(new ChasingEnemy(300.0f, 300.0f, 1.0f, 1.0f, gamesprites, walls));
                    break;
            }
        }
#endif
    }
}

public class RectangleConverter : JsonConverter<Rectangle>
{
    public override Rectangle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected start of object for Rectangle");

        var left = 0;
        var top = 0;
        var right = 0;
        var bottom = 0;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                return new Rectangle(left, top, right, bottom); // x, y, width, height

            if (reader.TokenType != JsonTokenType.PropertyName)
                throw new JsonException();

            var name = reader.GetString()!;
            if (name != "tileIds")
            {
                reader.Read();
                var value = reader.GetInt32();

                switch (name.ToLowerInvariant())
                {
                    case "left": left = value; break;
                    case "top": top = value; break;
                    case "right": right = value; break;
                    case "bottom": bottom = value; break;
                }
            }
        }

        throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, Rectangle value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("left", value.X);
        writer.WriteNumber("top", value.Y);
        writer.WriteNumber("right", value.Width);
        writer.WriteNumber("bottom", value.Height);
        writer.WriteEndObject();
    }
}

public class EdibleWallConverter : JsonConverter<EdibleWallData>
{
    public override EdibleWallData Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected start of object for EdibleWallData");

        var result = new EdibleWallData();
        int left = 0, top = 0, right = 0, bottom = 0;
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                result.Rect = new Rectangle(left, top, right, bottom);
                return result;
            }

            if (reader.TokenType != JsonTokenType.PropertyName)
                throw new JsonException();

            var name = reader.GetString()!;
            reader.Read();

            switch (name.ToLowerInvariant())
            {
                case "left":
                    left = reader.GetInt32();
                    break;
                case "top":
                    top = reader.GetInt32();
                    break;
                case "right":
                    right = reader.GetInt32();
                    break;
                case "bottom":
                    bottom = reader.GetInt32();
                    break;
                case "tileids":
                    result.TileIds = JsonSerializer.Deserialize<List<int>>(ref reader, options) ?? [];
                    break;
                case "otherscreen":
                    result.OtherScreen = reader.GetInt32();
                    break;
                case "othertiles":
                    result.OtherTiles = JsonSerializer.Deserialize<List<int>>(ref reader, options) ?? [];
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, EdibleWallData value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("left", value.Rect.X);
        writer.WriteNumber("top", value.Rect.Y);
        writer.WriteNumber("right", value.Rect.Width);
        writer.WriteNumber("bottom", value.Rect.Height);
        writer.WritePropertyName("tileIds");
        JsonSerializer.Serialize(writer, value.TileIds, options);
        writer.WriteNumber("otherScreen", value.OtherScreen);
        writer.WritePropertyName("otherTiles");
        JsonSerializer.Serialize(writer, value.OtherTiles, options);
        writer.WriteEndObject();
    }
}
