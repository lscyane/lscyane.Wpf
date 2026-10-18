using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace lscyane.Wpf.Controls;

/// <summary>
/// NumericUpDown のドラッグによる値変更方向
/// </summary>
public enum NumericUpDownDragDirection
{
    /// <summary>ドラッグによる値変更を無効にする</summary>
    None,
    /// <summary>左右のドラッグで値を変更する</summary>
    Horizontal,
    /// <summary>上下のドラッグで値を変更する</summary>
    Vertical,
}


/// <summary>
/// 数値入力コントロール
/// </summary>
public class NumericUpDown : System.Windows.Controls.Control
{
    private TextBox? _textBox;
    private Cursor? _textBoxCursor;
    private bool _isPointerPressed;
    private bool _isDragging;
    private bool _ownsMouseCapture;
    private NativePoint _dragStartPosition;
    private NativePoint _lastCursorPosition;


    static NumericUpDown()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericUpDown), new FrameworkPropertyMetadata(typeof(NumericUpDown)));
    }


    /// <summary>
    /// 実際の値
    /// </summary>
    public decimal Value
    {
        get { return (decimal)GetValue(ValueProperty); }
        set { SetValue(ValueProperty, value); }
    }
    /// <summary>依存プロパティ定義</summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register("Value",
            typeof(decimal),
            typeof(NumericUpDown),
            new FrameworkPropertyMetadata(0m, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceValue));
    /// <summary> 値の補正処理 </summary>
    private static object CoerceValue(DependencyObject d, object baseValue)
    {
        var control = (NumericUpDown)d;
        var value = (decimal)baseValue;
        return Math.Clamp(value, control.MinValue, control.MaxValue);
    }


    /// <summary>
    /// 表示値の変化量
    /// </summary>
    public decimal ValueStep
    {
        get { return (decimal)GetValue(ValueStepProperty); }
        set { SetValue(ValueStepProperty, value); }
    }
    /// <summary>依存プロパティ定義</summary>
    public static readonly DependencyProperty ValueStepProperty =
        DependencyProperty.Register(
            "ValueStep",
            typeof(decimal),
            typeof(NumericUpDown),
            new FrameworkPropertyMetadata(1m, OnValueStepChanged));
    /// <summary> ValueStep プロパティ変更時のコールバック </summary>
    private static void OnValueStepChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (NumericUpDown)d;
        control.ApplyValueBinding();
    }


    /// <summary>
    /// 値の最大値
    /// </summary>
    public decimal MaxValue
    {
        get { return (decimal)GetValue(MaxValueProperty); }
        set { SetValue(MaxValueProperty, value); }
    }
    /// <summary>依存プロパティ定義</summary>
    public static readonly DependencyProperty MaxValueProperty =
        DependencyProperty.Register("MaxValue",
            typeof(decimal),
            typeof(NumericUpDown),
            new FrameworkPropertyMetadata(decimal.MaxValue, (d, _) => ((NumericUpDown)d).CoerceValue(ValueProperty)));


    /// <summary>
    /// 値の最小値
    /// </summary>
    public decimal MinValue
    {
        get { return (decimal)GetValue(MinValueProperty); }
        set { SetValue(MinValueProperty, value); }
    }
    /// <summary>依存プロパティ定義</summary>
    public static readonly DependencyProperty MinValueProperty =
        DependencyProperty.Register("MinValue",
            typeof(decimal),
            typeof(NumericUpDown),
            new FrameworkPropertyMetadata(decimal.MinValue, (d, _) => ((NumericUpDown)d).CoerceValue(ValueProperty)));


    /// <summary>
    /// 内部テキストボックスの最大入力文字数
    /// </summary>
    public int MaxLength
    {
        get { return (int)GetValue(MaxLengthProperty); }
        set { SetValue(MaxLengthProperty, value); }
    }
    /// <summary>依存プロパティ定義</summary>
    public static readonly DependencyProperty MaxLengthProperty =
        DependencyProperty.Register("MaxLength",
            typeof(int),
            typeof(NumericUpDown),
            new FrameworkPropertyMetadata(0, OnMaxLengthChanged));
    /// <summary> MaxLength プロパティ変更時のコールバック </summary>
    private static void OnMaxLengthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (NumericUpDown)d;
        if (control._textBox is not null)
        {
            control._textBox.MaxLength = (int)e.NewValue;
        }
    }


    /// <summary>
    /// 入力可能文字を制限する正規表現パターン（入力後のテキスト全体に対してマッチ判定）
    /// <para>例: <c>^[\d]*$</c> → 数字のみ、<c>^[\d.\-]*$</c> → 数字・ピリオド・ハイフンのみ</para>
    /// </summary>
    /// <example>
    /// <!-- 数字のみ -->
    /// <local:NumericUpDown InputPattern = "^[\d]*$" />
    /// < !--数字・ピリオド・ハイフンのみ（負の小数対応） -->
    /// <local:NumericUpDown InputPattern = "^[\d.\-]*$" />
    /// < !--制限なし（デフォルト） -->
    /// <local:NumericUpDown />
    /// </example>
    public string? InputPattern
    {
        get { return (string?)GetValue(InputPatternProperty); }
        set { SetValue(InputPatternProperty, value); }
    }
    /// <summary>依存プロパティ定義</summary>
    public static readonly DependencyProperty InputPatternProperty =
        DependencyProperty.Register("InputPattern",
            typeof(string),
            typeof(NumericUpDown),
            new FrameworkPropertyMetadata(null));


    /// <summary>
    /// テキスト部分のドラッグで値を変更する方向
    /// </summary>
    public NumericUpDownDragDirection DragDirection
    {
        get { return (NumericUpDownDragDirection)GetValue(DragDirectionProperty); }
        set { SetValue(DragDirectionProperty, value); }
    }
    /// <summary>依存プロパティ定義</summary>
    public static readonly DependencyProperty DragDirectionProperty =
        DependencyProperty.Register(
            nameof(DragDirection),
            typeof(NumericUpDownDragDirection),
            typeof(NumericUpDown),
            new FrameworkPropertyMetadata(NumericUpDownDragDirection.None, OnDragDirectionChanged),
            IsValidDragDirection);
    private static bool IsValidDragDirection(object value)
    {
        return value is NumericUpDownDragDirection.None
            or NumericUpDownDragDirection.Horizontal
            or NumericUpDownDragDirection.Vertical;
    }

    private static void OnDragDirectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (NumericUpDown)d;
        control.UpdateTextBoxCursor();
        if ((NumericUpDownDragDirection)e.NewValue == NumericUpDownDragDirection.None)
        {
            control.EndDrag();
        }
    }


    /// <summary>
    /// ドラッグ中にマウスカーソルの画面位置を固定するかどうか
    /// </summary>
    public bool HoldCursorPosition
    {
        get { return (bool)GetValue(HoldCursorPositionProperty); }
        set { SetValue(HoldCursorPositionProperty, value); }
    }
    /// <summary>依存プロパティ定義</summary>
    public static readonly DependencyProperty HoldCursorPositionProperty =
        DependencyProperty.Register(
            nameof(HoldCursorPosition),
            typeof(bool),
            typeof(NumericUpDown),
            new FrameworkPropertyMetadata(false));


    /// <inheritdoc/>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // テンプレート再適用時に旧ハンドラーを解除
        if (_textBox is not null)
        {
            EndDrag();
            _textBox.PreviewTextInput -= TextBox_PreviewTextInput;
            DataObject.RemovePastingHandler(_textBox, TextBox_Pasting);
            _textBox.PreviewMouseLeftButtonDown -= TextBox_PreviewMouseLeftButtonDown;
            _textBox.PreviewMouseLeftButtonUp -= TextBox_PreviewMouseLeftButtonUp;
            _textBox.PreviewMouseMove -= TextBox_PreviewMouseMove;
            _textBox.LostMouseCapture -= TextBox_LostMouseCapture;
        }

        if (GetTemplateChild("PART_TextBox") is TextBox tb)
        {
            _textBox = tb;
            _textBoxCursor = tb.Cursor;
            _textBox.MaxLength = this.MaxLength;
            this.ApplyValueBinding();
            UpdateTextBoxCursor();

            _textBox.PreviewTextInput += TextBox_PreviewTextInput;
            DataObject.AddPastingHandler(_textBox, TextBox_Pasting);
            _textBox.PreviewMouseLeftButtonDown += TextBox_PreviewMouseLeftButtonDown;
            _textBox.PreviewMouseLeftButtonUp += TextBox_PreviewMouseLeftButtonUp;
            _textBox.PreviewMouseMove += TextBox_PreviewMouseMove;
            _textBox.LostMouseCapture += TextBox_LostMouseCapture;
        }

        if (GetTemplateChild("PART_UpButton") is Button upBtn)
        {
            upBtn.Click -= Up_Button_Click;
            upBtn.Click += Up_Button_Click;
        }
        if (GetTemplateChild("PART_DownButton") is Button dnBtn)
        {
            dnBtn.Click -= Down_Button_Click;
            dnBtn.Click += Down_Button_Click;
        }
    }


    /// <summary>
    /// Value プロパティのバインディングを TextBox に適用する
    /// </summary>
    private void ApplyValueBinding()
    {
        if (_textBox is not null)
        {
            // 外側 Value バインディングの UpdateSourceTrigger を読み取り、内側 TextBox に適用する
            var outerBinding = BindingOperations.GetBinding(this, ValueProperty);
            var trigger = outerBinding?.UpdateSourceTrigger == UpdateSourceTrigger.PropertyChanged
                ? UpdateSourceTrigger.PropertyChanged
                : UpdateSourceTrigger.LostFocus;

            // ValueStep の有効桁数に応じて0パディングされるようにする (有効桁数以上に設定できるようにすることも考慮してValueの桁数との大きい方を見る)
            var digits = Math.Max(GetDecimalPlaces(this.ValueStep), GetDecimalPlaces(this.Value));
            _textBox.SetBinding(TextBox.TextProperty, new Binding(nameof(Value))
            {
                RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent),
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = trigger,
                StringFormat = $"F{digits}", // 例: ValueStep=0.01 -> "F2"
            });
        }
    }


    /// <summary>
    /// decimal の小数点以下の桁数を取得する
    /// </summary>
    private static int GetDecimalPlaces(decimal value)
    {
        value = Math.Abs(value);
        var bits = decimal.GetBits(value);
        return (bits[3] >> 16) & 0x7F;
    }


    /// <summary>
    /// キー入力時に InputPattern で検証し、不一致の入力をブロックする
    /// </summary>
    private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        var pattern = this.InputPattern;
        if (string.IsNullOrEmpty(pattern))
        {
            return; // パターンが未設定の場合は制限なし
        }

        var tb = (TextBox)sender;
        var resultText = tb.Text.Remove(tb.SelectionStart, tb.SelectionLength).Insert(tb.SelectionStart, e.Text);
        if (!Regex.IsMatch(resultText, pattern))
        {
            e.Handled = true;
        }
    }


    /// <summary>
    /// ペースト時に InputPattern で検証し、不一致のペーストをキャンセルする
    /// </summary>
    private void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        var pattern = this.InputPattern;
        if (string.IsNullOrEmpty(pattern))
        {
            return; // パターンが未設定の場合は制限なし
        }

        if (e.DataObject.GetDataPresent(DataFormats.Text))
        {
            var tb = (TextBox)sender;
            var pasteText = (string)e.DataObject.GetData(DataFormats.Text);
            var resultText = tb.Text.Remove(tb.SelectionStart, tb.SelectionLength).Insert(tb.SelectionStart, pasteText);
            if (!Regex.IsMatch(resultText, pattern))
            {
                e.CancelCommand();
            }
        }
        else
        {
            e.CancelCommand();
        }
    }


    /// <summary>
    /// Upボタン押下 - インクリメント
    /// </summary>
    private void Up_Button_Click(object sender, RoutedEventArgs e)
    {
        this.Value = Math.Min(this.Value + this.ValueStep, this.MaxValue);
    }


    /// <summary>
    /// Downボタン押下 - デクリメント
    /// </summary>
    private void Down_Button_Click(object sender, RoutedEventArgs e)
    {
        this.Value = Math.Max(this.Value - this.ValueStep, this.MinValue);
    }


    private void UpdateTextBoxCursor()
    {
        if (_textBox is null)
        {
            return;
        }

        _textBox.Cursor = this.DragDirection switch
        {
            NumericUpDownDragDirection.Horizontal => Cursors.SizeWE,
            NumericUpDownDragDirection.Vertical => Cursors.SizeNS,
            _ => _textBoxCursor,
        };
    }


    private void TextBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _isPointerPressed = this.DragDirection != NumericUpDownDragDirection.None;
        _isDragging = false;
        if (_isPointerPressed)
        {
            _dragStartPosition = GetCursorPosition();
            _lastCursorPosition = _dragStartPosition;
        }
    }


    private void TextBox_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isPointerPressed || e.LeftButton != MouseButtonState.Pressed ||
            this.DragDirection == NumericUpDownDragDirection.None)
        {
            if (_isPointerPressed && e.LeftButton != MouseButtonState.Pressed)
            {
                EndDrag();
            }

            return;
        }

        var cursorPosition = GetCursorPosition();
        if (!_isDragging)
        {
            _isDragging = true;
            if (Mouse.Captured != _textBox)
            {
                _ownsMouseCapture = Mouse.Capture(_textBox, CaptureMode.SubTree);
                if (!_ownsMouseCapture)
                {
                    _isDragging = false;
                    _isPointerPressed = false;
                    return;
                }
            }
        }

        var referencePosition = this.HoldCursorPosition ? _dragStartPosition : _lastCursorPosition;
        var movement = this.DragDirection switch
        {
            NumericUpDownDragDirection.Horizontal => (long)cursorPosition.X - referencePosition.X,
            NumericUpDownDragDirection.Vertical => (long)referencePosition.Y - cursorPosition.Y,
            _ => 0L,
        };

        if (movement != 0)
        {
            ApplyDragMovement(movement);
        }

        _lastCursorPosition = this.HoldCursorPosition ? _dragStartPosition : cursorPosition;
        if (this.HoldCursorPosition &&
            (cursorPosition.X != _dragStartPosition.X || cursorPosition.Y != _dragStartPosition.Y))
        {
            SetCursorPosition(_dragStartPosition);
        }
    }


    private void TextBox_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        EndDrag();
    }


    private void TextBox_LostMouseCapture(object sender, MouseEventArgs e)
    {
        _isPointerPressed = false;
        _isDragging = false;
        _ownsMouseCapture = false;
    }


    private void EndDrag()
    {
        _isPointerPressed = false;
        _isDragging = false;
        if (_ownsMouseCapture)
        {
            _ownsMouseCapture = false;
            _textBox?.ReleaseMouseCapture();
        }
    }


    private void ApplyDragMovement(long movement)
    {
        var step = this.ValueStep;
        if (step == 0)
        {
            return;
        }

        decimal change;
        try
        {
            change = step * movement;
        }
        catch (OverflowException)
        {
            this.Value = (movement > 0) == (step > 0) ? this.MaxValue : this.MinValue;
            return;
        }

        try
        {
            this.Value = Math.Clamp(this.Value + change, this.MinValue, this.MaxValue);
        }
        catch (OverflowException)
        {
            this.Value = change > 0 ? this.MaxValue : this.MinValue;
        }
    }


    private static NativePoint GetCursorPosition()
    {
        if (!GetCursorPos(out var point))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        return point;
    }


    private static void SetCursorPosition(NativePoint point)
    {
        if (!SetCursorPos(point.X, point.Y))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
    }


    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out NativePoint point);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetCursorPos(int x, int y);
}
