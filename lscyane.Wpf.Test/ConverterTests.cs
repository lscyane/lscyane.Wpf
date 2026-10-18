using System;
using System.Globalization;
using System.Windows;
using System.Windows.Shell;
using lscyane.Wpf.Controls;
using lscyane.Wpf.Converter;
using Xunit;
using IdentityConverter = lscyane.Wpf.Converter.Test;

namespace lscyane.Wpf.Test;

public class ConverterTests
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    [Fact]
    public void NumericUpDown_DragPropertiesHaveRequestedDefaults()
    {
        Assert.Equal(NumericUpDownDragDirection.None,
            NumericUpDown.DragDirectionProperty.GetMetadata(typeof(NumericUpDown)).DefaultValue);
        Assert.Equal(false,
            NumericUpDown.HoldCursorPositionProperty.GetMetadata(typeof(NumericUpDown)).DefaultValue);
        Assert.True(NumericUpDown.DragDirectionProperty.IsValidValue(NumericUpDownDragDirection.Horizontal));
        Assert.True(NumericUpDown.DragDirectionProperty.IsValidValue(NumericUpDownDragDirection.Vertical));
        Assert.False(NumericUpDown.DragDirectionProperty.IsValidValue((NumericUpDownDragDirection)99));
    }

    /// <summary>
    /// BoolInvert が入力値と逆の値を前後変換で返すことを確認します。
    /// </summary>
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void BoolInvert_ConvertsBothDirections(bool input, bool expected)
    {
        var converter = new BoolInvert();

        Assert.Equal(expected, converter.Convert(input, typeof(bool), null!, Culture));
        Assert.Equal(expected, converter.ConvertBack(input, typeof(bool), null!, Culture));
    }

    /// <summary>
    /// BoolToProgressState が bool 値を進捗状態へ変換することを確認します。
    /// </summary>
    [Theory]
    [InlineData(true, TaskbarItemProgressState.Normal)]
    [InlineData(false, TaskbarItemProgressState.None)]
    public void BoolToProgressState_ConvertsBoolean(bool input, TaskbarItemProgressState expected)
    {
        var converter = new BoolToProgressState();

        Assert.Equal(expected, converter.Convert(input, typeof(TaskbarItemProgressState), null!, Culture));
    }

    /// <summary>
    /// BoolToVisibility が bool 値を表示状態へ変換することを確認します。
    /// </summary>
    [Theory]
    [InlineData(true, Visibility.Visible)]
    [InlineData(false, Visibility.Collapsed)]
    public void BoolToVisibility_ConvertsBoolean(bool input, Visibility expected)
    {
        var result = BoolToVisibility.CollapsedConverter.Convert(input, typeof(Visibility), null!, Culture);

        Assert.Equal(expected, result);
    }

    /// <summary>
    /// BoolToVisibility の AND 複数変換がすべての値を考慮することを確認します。
    /// </summary>
    [Fact]
    public void BoolToVisibility_MultiAndRequiresAllValues()
    {
        var converter = BoolToVisibility.CollapsedMultiAndConverter;

        Assert.Equal(Visibility.Visible, converter.Convert([true, true], typeof(Visibility), null!, Culture));
        Assert.Equal(Visibility.Collapsed, converter.Convert([true, false], typeof(Visibility), null!, Culture));
    }

    /// <summary>
    /// BoolToVisibility の OR 複数変換がいずれかの値を考慮することを確認します。
    /// </summary>
    [Fact]
    public void BoolToVisibility_MultiOrRequiresAnyValue()
    {
        var converter = BoolToVisibility.CollapsedMultiOrConverter;

        Assert.Equal(Visibility.Visible, converter.Convert([false, true], typeof(Visibility), null!, Culture));
        Assert.Equal(Visibility.Collapsed, converter.Convert([false, false], typeof(Visibility), null!, Culture));
    }

    /// <summary>
    /// DoubleToGridLength が NaN と有限値を Auto／Pixel に相互変換することを確認します。
    /// </summary>
    [Fact]
    public void DoubleToGridLength_MapsNaNToAutoAndFiniteValuesToPixels()
    {
        var converter = new DoubleToGridLength();

        Assert.Equal(GridLength.Auto, converter.Convert(double.NaN, typeof(GridLength), null!, Culture));
        Assert.Equal(new GridLength(128, GridUnitType.Pixel),
            converter.Convert(128d, typeof(GridLength), null!, Culture));
        Assert.Equal(double.NaN, converter.ConvertBack(GridLength.Auto, typeof(double), null!, Culture));
        Assert.Equal(128d, converter.ConvertBack(new GridLength(128), typeof(double), null!, Culture));
    }

    /// <summary>
    /// NullStringCheck が null と空でない文字列を判別することを確認します。
    /// </summary>
    [Fact]
    public void NullStringCheck_ReportsNullAndNonEmptyValues()
    {
        var converter = new NullStringCheck();

        Assert.Equal(false, converter.Convert(null!, typeof(bool), null!, Culture));
        Assert.Equal(true, converter.Convert("text", typeof(bool), null!, Culture));
    }

    /// <summary>
    /// NullStringCheck の反転コンバーターが判定結果を反転することを確認します。
    /// </summary>
    [Fact]
    public void NullStringCheck_InvertedConverterTreatsNullAsPresent()
    {
        Assert.Equal(true, NullStringCheck.InvConverter.Convert(null!, typeof(bool), null!, Culture));
        Assert.Equal(false, NullStringCheck.InvConverter.Convert("text", typeof(bool), null!, Culture));
    }

    /// <summary>
    /// Test コンバーターが値を変更せずに前後変換することを確認します。
    /// </summary>
    [Fact]
    public void IdentityConverter_ReturnsTheInput()
    {
        var input = "sample";

        Assert.Equal(input, IdentityConverter.Converter.Convert(input, typeof(string), null!, Culture));
        Assert.Equal(input, IdentityConverter.Converter.ConvertBack(input, typeof(string), null!, Culture));
    }

    /// <summary>
    /// DoubleToGridLength が Star 単位を double に戻せない場合に例外を返すことを確認します。
    /// </summary>
    [Fact]
    public void DoubleToGridLength_RejectsStarGridLengthOnConvertBack()
    {
        var converter = new DoubleToGridLength();

        Assert.Throws<InvalidOperationException>(() =>
            converter.ConvertBack(new GridLength(1, GridUnitType.Star), typeof(double), null!, Culture));
    }
}
