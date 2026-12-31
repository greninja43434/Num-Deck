namespace NumDeck
{
    /// <summary>Display data for one tile on the keypad layout.</summary>
    public sealed class KeyTileViewModel
    {
        public bool IsNumLock { get; set; }
        public string? KeyId { get; set; }
        public int GridRow { get; set; }
        public int GridColumn { get; set; }
        public int RowSpan { get; set; } = 1;
        public int ColumnSpan { get; set; } = 1;
        public string KeyChip { get; set; } = "";
        public string Category { get; set; } = "";
        public string Label { get; set; } = "";
        public string ActionHint { get; set; } = "";
        public string IconKey { get; set; } = "grid";
        public string ColorKey { get; set; } = "accent";
        public bool IsSelected { get; set; }
        public string Tooltip { get; set; } = "";
    }
}
