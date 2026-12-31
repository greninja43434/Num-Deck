using System.Collections.Generic;

namespace NumDeck.Core.Catalog
{
    public sealed class TileColorDef
    {
        public TileColorDef(string key, string label, string? hex)
        {
            Key = key;
            Label = label;
            Hex = hex;
        }

        public string Key { get; }
        public string Label { get; }

        /// <summary>Null means "use the theme accent color".</summary>
        public string? Hex { get; }
    }

    public static class TilePalette
    {
        private static readonly TileColorDef[] Definitions =
        {
            new TileColorDef("accent", "Theme accent", null),
            new TileColorDef("blue", "Blue", "#60A5FA"),
            new TileColorDef("violet", "Violet", "#A78BFA"),
            new TileColorDef("teal", "Teal", "#2DD4BF"),
            new TileColorDef("green", "Green", "#34D399"),
            new TileColorDef("amber", "Amber", "#FBBF24"),
            new TileColorDef("orange", "Orange", "#FB923C"),
            new TileColorDef("rose", "Rose", "#FB7185"),
            new TileColorDef("red", "Red", "#F87171"),
            new TileColorDef("slate", "Slate", "#94A3B8")
        };

        private static readonly Dictionary<string, TileColorDef> ByKey = Build();

        public static IReadOnlyList<TileColorDef> All => Definitions;

        public static TileColorDef? Find(string? key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }
            return ByKey.TryGetValue(key, out var def) ? def : null;
        }

        public static bool IsValid(string? key)
        {
            return !string.IsNullOrEmpty(key) && ByKey.ContainsKey(key);
        }

        private static Dictionary<string, TileColorDef> Build()
        {
            var map = new Dictionary<string, TileColorDef>();
            foreach (var def in Definitions)
            {
                map[def.Key] = def;
            }
            return map;
        }
    }
}
