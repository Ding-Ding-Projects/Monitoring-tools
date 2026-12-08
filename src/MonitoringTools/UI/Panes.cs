using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MonitoringTools.UI
{
    /// <summary>
    /// Panes side by side while each still gets its minimum width, each scrolling on its own; stacked in one scrolling
    /// column once the window is narrower than that (a small window, large text or display scaling), so no pane is ever
    /// cut off at the window's edge. Going back to side by side needs room to spare, so a scroll bar coming or going
    /// cannot flip it back and forth.
    /// </summary>
    public sealed class Panes : ContentControl
    {
        private readonly (FrameworkElement Content, double Min, double Star)[] _panes;
        private readonly double _gap;
        private bool? _stacked;

        public Panes(double gap, params (FrameworkElement Content, double Min, double Star)[] panes)
        {
            _gap = gap; _panes = panes;
            IsTabStop = false; Focusable = false;
            SizeChanged += (s, e) => { if (e.WidthChanged) Lay(e.NewSize.Width); };
            Loaded += (s, e) => Lay(ActualWidth);
        }

        /// <summary>True when the panes are stacked in one column.</summary>
        public bool Stacked => _stacked == true;

        /// <summary>The width the panes need side by side.</summary>
        public double Need => _panes.Sum(p => p.Min) + _gap * Math.Max(0, _panes.Length - 1);

        private void Lay(double width)
        {
            if (width <= 0) return;
            bool stacked = _stacked == true ? width < Need + 24 : width < Need;
            if (stacked == _stacked) return;
            _stacked = stacked;
            Release();
            if (!stacked)
            {
                var g = new Grid();
                for (int i = 0; i < _panes.Length; i++)
                {
                    if (i > 0) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(_gap) });
                    g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(_panes[i].Star, GridUnitType.Star), MinWidth = _panes[i].Min });
                    var sv = Scroller(_panes[i].Content);
                    Grid.SetColumn(sv, i * 2);
                    g.Children.Add(sv);
                }
                Content = g;
            }
            else
            {
                var sp = new StackPanel();
                for (int i = 0; i < _panes.Length; i++)
                {
                    var holder = new ContentControl { Content = _panes[i].Content, IsTabStop = false, Focusable = false, Margin = new Thickness(0, 0, 0, i < _panes.Length - 1 ? _gap : 0) };
                    sp.Children.Add(holder);
                }
                Content = Scroller(sp);
            }
        }

        /// <summary>Takes every pane out of the containers of the previous layout so it can be placed again.</summary>
        private void Release()
        {
            foreach (var (content, _, _) in _panes)
            {
                switch (content.Parent)
                {
                    case ScrollViewer sv: sv.Content = null; break;
                    case ContentControl cc: cc.Content = null; break;
                    case Panel p: p.Children.Remove(content); break;
                    case Decorator d: d.Child = null; break;
                }
            }
            Content = null;
        }

        private static ScrollViewer Scroller(UIElement content) => new ScrollViewer
        {
            Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false,
        };
    }
}
