namespace NumDeck.Core.Models
{
    /// <summary>A value/label pair used by dropdowns in the app.</summary>
    public sealed class SelectOption
    {
        public SelectOption(string value, string label, string hint = "")
        {
            Value = value;
            Label = label;
            Hint = hint;
        }

        public string Value { get; }
        public string Label { get; }
        public string Hint { get; }
    }
}
