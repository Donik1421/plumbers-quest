using Microsoft.Xna.Framework;
using PlumberQuest.Entities;
using PlumberQuest.Physics;
using System.Collections.Generic;
using System.Xml.Linq;
using System;

namespace PlumberQuest.Level;

/// <summary>
/// Lightweight Tiled (.tmx) loader.
/// Reads: object layer for entity spawning, tile layers for collision.
/// For v1.0 the tile layers also drive visual rendering via a simple tile atlas.
/// </summary>
public class TiledMapLoader
{
    public const int TileSize = 16;

    public int MapWidthTiles  { get; private set; }
    public int MapHeightTiles { get; private set; }
    public int PixelWidth     => MapWidthTiles  * TileSize;
    public int PixelHeight    => MapHeightTiles * TileSize;

    // tile GID arrays per layer
    public int[]? CollisionLayer  { get; private set; }
    public int[]? BackgroundLayer { get; private set; }
    public int[]? ForegroundLayer { get; private set; }

    // Entity spawn data
    public List<EntitySpawn> Spawns { get; private set; } = new();

    public void Load(string filePath)
    {
        var doc  = XDocument.Load(filePath);
        var map  = doc.Root ?? throw new InvalidOperationException("Invalid TMX file");

        MapWidthTiles  = int.Parse(map.Attribute("width")?.Value  ?? "0");
        MapHeightTiles = int.Parse(map.Attribute("height")?.Value ?? "0");

        foreach (var layer in map.Elements("layer"))
        {
            string name = layer.Attribute("name")?.Value ?? "";
            int[]  data = ParseLayerData(layer);

            if (name.Equals("Collision",   StringComparison.OrdinalIgnoreCase)) CollisionLayer  = data;
            else if (name.Equals("Background", StringComparison.OrdinalIgnoreCase)) BackgroundLayer = data;
            else if (name.Equals("Foreground", StringComparison.OrdinalIgnoreCase)) ForegroundLayer = data;
        }

        foreach (var objGroup in map.Elements("objectgroup"))
        {
            foreach (var obj in objGroup.Elements("object"))
            {
                float x = float.Parse(obj.Attribute("x")?.Value  ?? "0");
                float y = float.Parse(obj.Attribute("y")?.Value  ?? "0");
                string type = obj.Attribute("type")?.Value ?? obj.Attribute("name")?.Value ?? "";
                Spawns.Add(new EntitySpawn(type, new Vector2(x, y)));
            }
        }
    }

    private static int[] ParseLayerData(XElement layer)
    {
        var dataEl = layer.Element("data");
        if (dataEl == null) return Array.Empty<int>();

        string encoding = dataEl.Attribute("encoding")?.Value ?? "csv";
        if (encoding == "csv")
        {
            var parts = dataEl.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var result = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                int.TryParse(parts[i], out result[i]);
            return result;
        }
        return Array.Empty<int>();
    }

    public void BuildColliders(PhysicsWorld world)
    {
        // Fall back to BackgroundLayer if no dedicated Collision layer exists
        int[]? layer = CollisionLayer ?? BackgroundLayer;
        if (layer == null) return;
        for (int i = 0; i < layer.Length; i++)
        {
            if (layer[i] == 0) continue;
            int col = i % MapWidthTiles;
            int row = i / MapWidthTiles;
            world.AddStaticCollider(new AABB(col * TileSize, row * TileSize, TileSize, TileSize));
        }
    }

    /// <summary>Return block entities for all brick/question tiles in the collision layer (GID-based).</summary>
    public List<Block> BuildBlocks()
    {
        int[]? layer = CollisionLayer ?? BackgroundLayer;
        var blocks = new List<Block>();
        if (layer == null) return blocks;
        for (int i = 0; i < layer.Length; i++)
        {
            int gid = layer[i];
            if (gid == 0) continue;
            int col = i % MapWidthTiles;
            int row = i / MapWidthTiles;
            // Convention: GID 3 = Brick, GID 4 = Question
            if (gid == 3) blocks.Add(new Block(BlockType.Brick,    new Vector2(col * TileSize, row * TileSize)));
            if (gid == 4) blocks.Add(new Block(BlockType.Question, new Vector2(col * TileSize, row * TileSize)));
        }
        return blocks;
    }
}

public record EntitySpawn(string Type, Vector2 Position);
