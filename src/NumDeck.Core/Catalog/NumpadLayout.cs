using System.Collections.Generic;

namespace NumDeck.Core.Catalog
{
    /// <summary>
    /// Physical numpad keys. We identify keys by scan code and the extended-key flag,
    /// so the top number row and the dedicated arrow/home cluster are never captured.
    /// </summary>
    public sealed class NumpadKeyDef
    {
        public NumpadKeyDef(string id, string keyName, string onLabel, string offLabel, int scanCode, bool extended)
        {
            Id = id;
            KeyName = keyName;
            OnLabel = onLabel;
            OffLabel = offLabel;
            ScanCode = scanCode;
            Extended = extended;
        }

        public string Id { get; }
        public string KeyName { get; }

        /// <summary>Key cap with Num Lock ON (numbers layer).</summary>
        public string OnLabel { get; }

        /// <summary>Key cap with Num Lock OFF (navigation layer).</summary>
        public string OffLabel { get; }

        public int ScanCode { get; }

        /// <summary>True for the two numpad keys that send the E0 prefix (Divide and Enter).</summary>
        public bool Extended { get; }
    }

    public static class NumpadLayout
    {
        private static readonly NumpadKeyDef[] Definitions =
        {
            new NumpadKeyDef("num7", "Numpad 7", "7", "Home", 0x47, false),
            new NumpadKeyDef("num8", "Numpad 8", "8", "Up", 0x48, false),
            new NumpadKeyDef("num9", "Numpad 9", "9", "PgUp", 0x49, false),
            new NumpadKeyDef("numDivide", "Numpad /", "/", "/", 0x35, true),
            new NumpadKeyDef("numMultiply", "Numpad *", "*", "*", 0x37, false),
            new NumpadKeyDef("numSubtract", "Numpad -", "-", "-", 0x4A, false),
            new NumpadKeyDef("numAdd", "Numpad +", "+", "+", 0x4E, false),
            new NumpadKeyDef("num4", "Numpad 4", "4", "Left", 0x4B, false),
            new NumpadKeyDef("num5", "Numpad 5", "5", "Clear", 0x4C, false),
            new NumpadKeyDef("num6", "Numpad 6", "6", "Right", 0x4D, false),
            new NumpadKeyDef("num1", "Numpad 1", "1", "End", 0x4F, false),
            new NumpadKeyDef("num2", "Numpad 2", "2", "Down", 0x50, false),
            new NumpadKeyDef("num3", "Numpad 3", "3", "PgDn", 0x51, false),
            new NumpadKeyDef("numDecimal", "Numpad .", ".", "Del", 0x53, false),
            new NumpadKeyDef("num0", "Numpad 0", "0", "Ins", 0x52, false),
            new NumpadKeyDef("numEnter", "Numpad Enter", "Enter", "Enter", 0x1C, true)
        };

        private static readonly Dictionary<string, NumpadKeyDef> ById = BuildById();
        private static readonly Dictionary<int, NumpadKeyDef> BySignature = BuildBySignature();

        /// <summary>All 16 remappable keys. Num Lock itself stays as the layer switch.</summary>
        public static IReadOnlyList<NumpadKeyDef> ActionKeys => Definitions;

        public static NumpadKeyDef? Find(string? keyId)
        {
            if (string.IsNullOrEmpty(keyId))
            {
                return null;
            }
            return ById.TryGetValue(keyId, out var def) ? def : null;
        }

        /// <summary>Finds a numpad key from its raw scan code and extended flag.</summary>
        public static NumpadKeyDef? FindByScan(int scanCode, bool extended)
        {
            var signature = (scanCode & 0xFF) | (extended ? 0x100 : 0);
            return BySignature.TryGetValue(signature, out var def) ? def : null;
        }

        public static string? IdFromScan(int scanCode, bool extended)
        {
            return FindByScan(scanCode, extended)?.Id;
        }

        private static Dictionary<string, NumpadKeyDef> BuildById()
        {
            var map = new Dictionary<string, NumpadKeyDef>();
            foreach (var def in Definitions)
            {
                map[def.Id] = def;
            }
            return map;
        }

        private static Dictionary<int, NumpadKeyDef> BuildBySignature()
        {
            var map = new Dictionary<int, NumpadKeyDef>();
            foreach (var def in Definitions)
            {
                map[def.ScanCode | (def.Extended ? 0x100 : 0)] = def;
            }
            return map;
        }
    }
}
