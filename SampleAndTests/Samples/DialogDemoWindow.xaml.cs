using System.Windows;
using lscyane.Core.Mvvm;

namespace SampleAndTests.Samples;

public partial class DialogDemoWindow : Window
{
    /// <summary>
    /// ダイアログの画面要素を初期化します。
    /// </summary>
    public DialogDemoWindow()
    {
        InitializeComponent();
    }


    /// <summary>
    /// ダイアログを受諾として閉じる要求を ViewModel に渡します。
    /// </summary>
    private void Accept_Click(object sender, RoutedEventArgs e)
    {
        ((DialogDemoViewModel)DataContext).Complete(true);
    }


    /// <summary>
    /// ダイアログをキャンセルとして閉じる要求を ViewModel に渡します。
    /// </summary>
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        ((DialogDemoViewModel)DataContext).Complete(false);
    }
}


/// <summary>
/// ダイアログサービスの動作確認に使用する ViewModel です。
/// </summary>
public sealed class DialogDemoViewModel : DialogViewModelBase
{
    public string Message { get; private set; } = string.Empty;


    /// <summary>
    /// 呼び出し元から受け取ったメッセージを表示用プロパティに設定します。
    /// </summary>
    public override void OnDialogPreviewOpen(DialogParameters? parameter)
    {
        Message = parameter?.GetValue<string>("Message") ?? "メッセージパラメーターがありません。";
        OnPropertyChanged(nameof(Message));
        Title = "DialogService のサンプル";
    }


    /// <summary>
    /// 指定した結果でダイアログを閉じるよう要求します。
    /// </summary>
    public void Complete(bool accepted)
    {
        OnRequestClose(accepted);
    }
}
