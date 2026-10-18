using lscyane.Core.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace lscyane.Wpf.Services;


/// <summary>
/// IDialogService の実装
/// </summary>
public class DialogService : IDialogService
{
    public static DialogService? Main { get; set; } = null;

    /// <summary> オーナーウインドウのインスタンス </summary>
    Window Owner;

    /// <summary> 登録されたダイアログの管理。Key=View, Value=ViewModel </summary>
    Dictionary<Type,Type> DialogDefinitions = new Dictionary<Type, Type>();


    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="owner">オーナーウインドウのインスタンス</param>
    public DialogService(Window owner)
    {
        this.Owner = owner;
    }


    /// <summary>
    /// ダイアログの登録
    /// </summary>
    /// <typeparam name="TView"></typeparam>
    /// <typeparam name="TViewModel"></typeparam>
    public void RegisterDialog<TView, TViewModel>()
    {
        this.DialogDefinitions.Add(typeof(TView), typeof(TViewModel));
    }


    /// <summary>
    /// ダイアログをモードレスで表示します
    /// </summary>
    /// <param name="vm_type">表示するダイアログ ViewModel の型。</param>
    /// <param name="parameter">ダイアログ表示前処理に渡すパラメーター。</param>
    /// <param name="result_action">ダイアログが閉じたときに結果を受け取る処理。</param>
    /// <exception cref="InvalidOperationException"></exception>
    public void Show(Type vm_type, DialogParameters? parameter = null, Action<bool,object>? result_action = null)
    {
        // ダイアログのインスタンスを取得と共通前処理
        var d_view = GetDialogViewWithPreProcess(vm_type, parameter, false, result_action);

        // ダイアログを表示
        d_view.Show();
    }


    /// <summary>
    /// ダイアログをモーダルで表示します
    /// </summary>
    /// <param name="vm_type">表示するダイアログ ViewModel の型。</param>
    /// <param name="parameter">ダイアログ表示前処理に渡すパラメーター。</param>
    /// <param name="result_action">ダイアログが閉じたときに結果を受け取る処理。</param>
    /// <exception cref="InvalidOperationException"></exception>
    public void ShowDialog(Type vm_type, DialogParameters? parameter = null, Action<bool,object>? result_action = null)
    {
        // ダイアログのインスタンスを取得と共通前処理
        var d_view = GetDialogViewWithPreProcess(vm_type, parameter, true, result_action);

        // ダイアログを表示
        var result = d_view.ShowDialog();

        // 結果を処理
        result_action?.Invoke(d_view.DialogResult ?? false, d_view.Tag ?? new object());
    }


    /// <summary>
    /// 登録情報からダイアログを生成し、オーナー、ViewModel、結果処理を設定します。
    /// </summary>
    /// <param name="vm_type">生成するダイアログに対応する ViewModel の型。</param>
    /// <param name="parameter">表示前処理に渡すパラメーター。</param>
    /// <param name="isModal">モーダル表示の場合は <see langword="true"/>。</param>
    /// <param name="result_action">ダイアログ終了時に呼び出す結果処理。</param>
    /// <returns>初期化済みのダイアログウィンドウ。</returns>
    private Window GetDialogViewWithPreProcess(
        Type vm_type,
        DialogParameters? parameter,
        bool isModal,
        Action<bool, object>? result_action)
    {
        // name に対応する ViewModel を探す
        var dialog = DialogDefinitions.FirstOrDefault(kvp => kvp.Value == vm_type);
        if ((dialog.Value == null)
         || (dialog.Key == null)
        ) {
            throw new InvalidOperationException($"Dialog with name '{vm_type}' is not registered.");
        }

        // ダイアログのインスタンスを生成
        if (Activator.CreateInstance(dialog.Key) is not Window d_view)
        {
            throw new InvalidOperationException($"Failed to create dialog of type '{dialog.Key.FullName}'.");
        }
        if (d_view.DataContext is not DialogViewModelBase d_viewmodel)
        {
            // VMのインスタンス及びDataContextは View のコンストラクタで作られなければここで作る (InvokeCommandの関係でInitializeComponentの前にDataContextを設定しないといけないなど)
            if (Activator.CreateInstance(dialog.Value) is not DialogViewModelBase new_vm)
            {
                throw new InvalidOperationException($"Failed to create dialog of type '{dialog.Value.FullName}'.");
            }
            d_view.DataContext = new_vm;
            d_viewmodel = new_vm;
        }

        // ダイアログのオーナーを設定
        if (this.Owner.IsLoaded)
        {
            d_view.Owner = this.Owner;
        }

        // VM からの終了要求を保存し、モードに合わせてウィンドウを閉じます。
        bool dialogResult = false;
        d_viewmodel.RequestClose += (result, args) =>
        {
            dialogResult = result;
            // モードレスウィンドウでは DialogResult を設定できないため、モーダル時のみ設定します。
            if (isModal)
            {
                d_view.DialogResult = result;
            }
            d_view.Tag = args;
            d_view.Close();
        };

        if (!isModal && result_action is not null)
        {
            // モードレス表示の結果は、ウィンドウが閉じた後に通知します。
            d_view.Closed += (_, _) => result_action(dialogResult, d_view.Tag ?? new object());
        }

        // ダイアログ表示前の処理
        d_viewmodel.OnDialogPreviewOpen(parameter);

        return d_view;
    }

}
