using System;
using System.Windows;
using System.Windows.Controls;
using lscyane.Core.Mvvm;
using lscyane.Wpf.Controls;
using lscyane.Wpf.Services;
using lscyane.Wpf.Utils;

namespace SampleAndTests.Samples;

public partial class ServicesAndHelpersSample : UserControl
{
    /// <summary>
    /// サービスと Visual ツリー支援機能の操作例を初期化します。
    /// </summary>
    public ServicesAndHelpersSample()
    {
        InitializeComponent();
    }


    /// <summary>
    /// オーナー付きメッセージボックスを表示し、選択結果を画面に出力します。
    /// </summary>
    private void ShowMessageBox_Click(object sender, RoutedEventArgs e)
    {
        var owner = Window.GetWindow(this);
        var result = owner is null
            ? OwneredMessageBox.Show("OwneredMessageBox が表示したメッセージです。", "サンプル")
            : OwneredMessageBox.Show(owner, "OwneredMessageBox が表示したメッセージです。", "サンプル",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
        MessageBoxResult.Text = $"選択結果: {result}";
    }


    /// <summary>
    /// パラメーター付きのモーダルダイアログを表示します。
    /// </summary>
    private void OpenModalDialog_Click(object sender, RoutedEventArgs e)
    {
        var parameters = new DialogParameters();
        parameters.Add("Message", "この文章は DialogParameters を通じて渡されました。");
        CreateDialogService().ShowDialog(typeof(DialogDemoViewModel), parameters,
            (accepted, _) => DialogResult.Text = accepted ? "ダイアログを確定しました。" : "ダイアログをキャンセルしました。");
    }


    /// <summary>
    /// パラメーター付きのモードレスダイアログを表示します。
    /// </summary>
    private void OpenModelessDialog_Click(object sender, RoutedEventArgs e)
    {
        var parameters = new DialogParameters();
        parameters.Add("Message", "ウィンドウを閉じるとモードレス表示の結果を受け取ります。");
        CreateDialogService().Show(typeof(DialogDemoViewModel), parameters,
            (accepted, _) => DialogResult.Text = accepted ? "モードレスダイアログを確定しました。" : "モードレスダイアログをキャンセルしました。");
    }


    /// <summary>
    /// 現在のウィンドウをオーナーとするダイアログサービスを生成・登録します。
    /// </summary>
    private DialogService CreateDialogService()
    {
        var owner = Window.GetWindow(this);
        if (owner is null)
        {
            throw new InvalidOperationException("The dialog sample must be hosted in a Window.");
        }

        var service = new DialogService(owner);
        service.RegisterDialog<DialogDemoWindow, DialogDemoViewModel>();
        return service;
    }


    /// <summary>
    /// Visual ツリーから StackPanel の祖先を検索し、結果を表示します。
    /// </summary>
    private void FindVisualParent_Click(object sender, RoutedEventArgs e)
    {
        var parent = VisualHelper.FindVisualParent<StackPanel>((DependencyObject)sender);
        VisualTreeResult.Text = parent is null
            ? "StackPanel の祖先が見つかりません。"
            : $"見つかった祖先: {parent.Name}";
    }
}
