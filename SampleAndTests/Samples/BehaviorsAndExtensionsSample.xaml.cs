using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace SampleAndTests.Samples;

public partial class BehaviorsAndExtensionsSample : UserControl
{
    private int _entryNumber;
    private readonly SampleCommands _commands;


    /// <summary>
    /// Behavior とイベントコマンド拡張の操作例を初期化します。
    /// </summary>
    public BehaviorsAndExtensionsSample()
    {
        _commands = new SampleCommands();
        DataContext = _commands;
        InitializeComponent();
        _commands.Entries.Add("初期項目 1");
        _commands.Entries.Add("初期項目 2");
        _entryNumber = 2;
    }


    /// <summary>
    /// 自動スクロールの確認用項目を末尾に追加します。
    /// </summary>
    private void AppendItem_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _commands.Entries.Add($"追加項目 {++_entryNumber}");
    }


    /// <summary>
    /// 自動スクロールの確認用項目をすべて削除します。
    /// </summary>
    private void ClearItems_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _commands.Entries.Clear();
    }
}


/// <summary>
/// サンプル画面で共有する項目コレクションとイベントコマンドを提供します。
/// </summary>
public sealed class SampleCommands : INotifyPropertyChanged
{
    private string _lastKey = "キー入力はまだありません。";


    /// <summary>
    /// 自動スクロール確認用の文字列項目一覧を取得します。
    /// </summary>
    public ObservableCollection<string> Entries { get; } = [];


    /// <summary>
    /// キー入力を記録するコマンドを取得します。
    /// </summary>
    public ICommand LogKeyCommand { get; }


    /// <summary>
    /// 最後に受け取ったキー入力の説明を取得します。
    /// </summary>
    public string LastKey
    {
        get => _lastKey;
        private set
        {
            _lastKey = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LastKey)));
        }
    }


    /// <summary>
    /// キー入力コマンドと通知対象の状態を初期化します。
    /// </summary>
    public SampleCommands()
    {
        LogKeyCommand = new RelayCommand(parameter =>
        {
            if (parameter is KeyEventArgs args)
            {
                LastKey = $"KeyDown: {args.Key}（発生元: {args.OriginalSource.GetType().Name}）";
            }
        });
    }


    /// <summary>
    /// ViewModel のプロパティ変更イベントです。
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;
}


/// <summary>
/// 実行時の引数を委譲先に渡す簡易コマンドを表します。
/// </summary>
internal sealed class RelayCommand(Action<object?> execute) : ICommand
{
    /// <summary>
    /// コマンド実行可否の再評価通知イベントです。
    /// </summary>
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }


    /// <summary>
    /// コマンドを実行できるかを返します。
    /// </summary>
    public bool CanExecute(object? parameter) => true;


    /// <summary>
    /// 登録された処理を引数とともに実行します。
    /// </summary>
    public void Execute(object? parameter) => execute(parameter);
}
