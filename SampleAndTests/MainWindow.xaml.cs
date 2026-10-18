using System.Windows;
using System.Windows.Controls;

namespace SampleAndTests;

public partial class MainWindow : Window
{
    /// <summary>
    /// 画面を初期化し、サンプル一覧と初期表示を設定します。
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        SampleTree.ItemsSource = SampleCatalog.Categories;
        NavigateTo(SampleCatalog.Categories[0].Samples[0]);
    }

    /// <summary>
    /// 初期カテゴリを展開し、最初のサンプルをナビゲーション上で選択します。
    /// </summary>
    private void SampleTree_Loaded(object sender, RoutedEventArgs e)
    {
        if (SampleTree.ItemContainerGenerator.ContainerFromIndex(0) is not TreeViewItem categoryItem)
        {
            return;
        }

        categoryItem.IsExpanded = true;
        categoryItem.UpdateLayout();
        if (categoryItem.ItemContainerGenerator.ContainerFromIndex(0) is TreeViewItem sampleItem)
        {
            sampleItem.IsSelected = true;
        }
    }

    /// <summary>
    /// 選択されたサンプル項目に応じて表示内容を切り替えます。
    /// </summary>
    private void SampleTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is SampleEntry sample)
        {
            NavigateTo(sample);
        }
    }

    /// <summary>
    /// サンプルの見出し、説明、ビューを表示領域に設定します。
    /// </summary>
    private void NavigateTo(SampleEntry sample)
    {
        PageTitle.Text = sample.Title;
        PageDescription.Text = sample.Description;
        PageHost.Content = sample.CreateView();
    }
}
