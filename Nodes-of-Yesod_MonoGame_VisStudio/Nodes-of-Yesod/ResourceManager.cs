using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Nodes_of_Yesod;

public class ResourceManager(
    Texture2D gameSprites,
    List<BaseEnemy> enemies)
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
                Converters =
                {
                    new RectangleConverter(),
                    new EdibleWallConverter()
                }
            };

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
        var debugPlats = Screens[screenCounter].RectangleList;
        var edibleWalls = Screens[screenCounter].EdibleWall;
        debugPlats.AddRange(edibleWalls.Select(ew => ew.Rect));

        foreach (var en in jsonEnemies)
        {
            en.Sprite = gameSprites;
            en.platforms = debugPlats;
            enemies.Add(en);
        }

// #if DEBUG
//         enemies.Add(new SpringBear(Rand.Next(100, 180), Rand.Next(100, 400), 1.0f, 1.0f,
//             gameSprites, debugPlats));
//         enemies.Add(new BlueThingy(Rand.Next(100, 400), Rand.Next(100, 400), 1.0f, 1.0f,
//             gameSprites, debugPlats));
// #else
        for (var j = 0; j < 3; j++)
        {
            var floatingEnemies = Rand.Next(1, 6);
            switch (floatingEnemies)
            {
                case 1:
                case 4:
                    enemies.Add(new SpringBear(Rand.Next(100, 400), Rand.Next(100, 400), 1.0f, 
                        1.0f, gameSprites, debugPlats));
                    break;
                case 2:
                case 5:
                    enemies.Add(new BlueThingy(Rand.Next(100, 400), Rand.Next(100, 400), 1.0f, 
                        1.0f, gameSprites, debugPlats));
                    break;
                case 3:
                case 6:
                    enemies.Add(new ChasingEnemy(300.0f, 300.0f, 1.0f, 1.0f, 
                        gameSprites, debugPlats));
                    break;
            }
        }
// #endif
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
                return new Rectangle(left, top, right, bottom);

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

// "screenCounter": 32,
// "edibleWall": [
// {
//     "left": 20,
//     "top": 370,
//     "right": 40,
//     "bottom": 100,
//     "tileIds": [
//     10,
//     11
//         ],
//     "otherScreen": 32,
//     "otherTiles": [
//     30,
//     33
//         ]
// }
// ],

public class EdibleWallConverter : JsonConverter<EdibleWall>
{
    public override EdibleWall Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected start of object for EdibleWall");

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var left = root.GetProperty("left").GetInt32();
        var top = root.GetProperty("top").GetInt32();
        var right = root.GetProperty("right").GetInt32();
        var bottom = root.GetProperty("bottom").GetInt32();

        return new EdibleWall
        {
            Rect = new Rectangle(
                left, top, right, bottom),
                // Math.Min(left, right),
                // Math.Min(top, bottom),
                // Math.Abs(right - left),
                // Math.Abs(bottom - top)),
            TileIds = root.GetProperty("tileIds").Deserialize<List<int>>(options) ?? [],
            OtherScreen = root.GetProperty("otherScreen").GetInt32(),
            OtherTiles = root.GetProperty("otherTiles").Deserialize<List<int>>(options) ?? []
        };
    }

    public override void Write(Utf8JsonWriter writer, EdibleWall value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("left", value.Rect.Left);
        writer.WriteNumber("top", value.Rect.Top);
        writer.WriteNumber("right", value.Rect.Right);
        writer.WriteNumber("bottom", value.Rect.Bottom);
        writer.WritePropertyName("tileIds");
        JsonSerializer.Serialize(writer, value.TileIds, options);
        writer.WriteNumber("otherScreen", value.OtherScreen);
        writer.WritePropertyName("otherTiles");
        JsonSerializer.Serialize(writer, value.OtherTiles, options);
        writer.WriteEndObject();
    }
}