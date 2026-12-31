using System;
using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NumDeck.Core.Catalog;

namespace NumDeck.Controls
{
    /// <summary>A vector icon drawn from the built-in icon library.</summary>
    public sealed class IconPath : Shape
    {
        private static readonly ConcurrentDictionary<string, Geometry> GeometryCache = new ConcurrentDictionary<string, Geometry>();

        public static readonly DependencyProperty IconKeyProperty = DependencyProperty.Register(
            nameof(IconKey),
            typeof(string),
            typeof(IconPath),
            new PropertyMetadata(null, OnIconKeyChanged));

        public IconPath()
        {
            Stretch = Stretch.Uniform;
            StrokeThickness = 1.8;
            StrokeStartLineCap = PenLineCap.Round;
            StrokeEndLineCap = PenLineCap.Round;
            StrokeLineJoin = PenLineJoin.Round;
            Fill = Brushes.Transparent;
            SnapsToDevicePixels = true;
            IsHitTestVisible = false;
        }

        public string? IconKey
        {
            get => (string?)GetValue(IconKeyProperty);
            set => SetValue(IconKeyProperty, value);
        }

        protected override Geometry DefiningGeometry => GeometryFor(IconKey);

        private static void OnIconKeyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is IconPath icon)
            {
                icon.InvalidateMeasure();
                icon.InvalidateVisual();
            }
        }

        private static Geometry GeometryFor(string? key)
        {
            return GeometryCache.GetOrAdd(key ?? "", k =>
            {
                try
                {
                    var geometry = Geometry.Parse(IconLibrary.GetPathData(k));
                    if (geometry.CanFreeze)
                    {
                        geometry.Freeze();
                    }
                    return geometry;
                }
                catch
                {
                    var fallback = Geometry.Parse(IconLibrary.GetPathData("grid"));
                    fallback.Freeze();
                    return fallback;
                }
            });
        }
    }
}
