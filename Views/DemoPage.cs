using System.Windows;
using System.Windows.Controls;

namespace IceTea.Wpf.Core.Demo.Views
{
    public class DemoPage : ContentControl
    {
        static DemoPage()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DemoPage), new FrameworkPropertyMetadata(typeof(DemoPage)));
        }

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(DemoPage), new PropertyMetadata(string.Empty));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
            nameof(Description), typeof(string), typeof(DemoPage), new PropertyMetadata(string.Empty));

        public string Description
        {
            get => (string)GetValue(DescriptionProperty);
            set => SetValue(DescriptionProperty, value);
        }

        public static readonly DependencyProperty SnippetProperty = DependencyProperty.Register(
            nameof(Snippet), typeof(string), typeof(DemoPage), new PropertyMetadata(string.Empty));

        public string Snippet
        {
            get => (string)GetValue(SnippetProperty);
            set => SetValue(SnippetProperty, value);
        }
    }
}