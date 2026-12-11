using System;
using System.Collections.Generic;
using Newtonsoft.Json;

public class SaveEntry
{
    [JsonProperty("name")]
    public string Name { get; set; } = "";

    [JsonProperty("file")]
    public string FileName { get; set; } = "";

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class Position
{
    [JsonProperty("x")]
    public int X { get; set; }

    [JsonProperty("y")]
    public int Y { get; set; }
}

public class SaveData
{
    [JsonProperty("character")]
    public string Character { get; set; } = "";

    [JsonProperty("map")]
    public string Map { get; set; } = "";

    [JsonProperty("position")]
    public Position Position { get; set; } = new Position();

    [JsonProperty("health")]
    public int Health { get; set; }

    [JsonProperty("inventory")]
    public List<string> Inventory { get; set; } = new List<string>();
}
