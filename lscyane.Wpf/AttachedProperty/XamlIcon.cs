using System;
using System.Windows;

namespace lscyane.Wpf.AttachedProperty;

/// <summary>
/// Viewboxで定義されたXAMLアイコンを表示するための添付プロパティ
/// </summary>
/// <example>
/// <MenuItem lw:XamlIcon.Source="/Rhytica;component/Resources/Icon/RunAll.xaml"/>
/// </example>
[System.Reflection.Obfuscation]
public static class XamlIcon
{
    // 添付プロパティ
    public static readonly DependencyProperty SourceProperty =
        DependencyProperty.RegisterAttached(
            "Source",
            typeof(string),
            typeof(XamlIcon),
            new PropertyMetadata(null, OnSourceChanged));
    public static void SetSource(DependencyObject obj, string value) => obj.SetValue(SourceProperty, value);
    public static string GetSource(DependencyObject obj) => (string)obj.GetValue(SourceProperty);


    private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        FrameworkElement? runIcon = null;

        if ((e.NewValue is string value)
         && (string.IsNullOrEmpty(value) == false)
        ) {
            var uri = new Uri(value, UriKind.Relative);
            runIcon = (FrameworkElement)Application.LoadComponent(uri);
        }

        if (d is System.Windows.Controls.ContentControl cc)
        {
            cc.Content = runIcon;
        }
        else if (d is System.Windows.Controls.MenuItem mi)
        {
            mi.Icon = runIcon;
        }
    }
}