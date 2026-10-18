using System;
using System.Collections.Generic;
using System.Windows.Controls;
using SampleAndTests.Samples;

namespace SampleAndTests;

/// <summary>
/// ナビゲーションに表示するサンプルカテゴリを表します。
/// </summary>
public sealed record SampleCategory(string Title, IReadOnlyList<SampleEntry> Samples);

/// <summary>
/// 表示名、説明、サンプルビュー生成処理をまとめた項目を表します。
/// </summary>
public sealed record SampleEntry(string Title, string Description, Func<UserControl> CreateView);

/// <summary>
/// サンプルアプリケーションに収録する機能とビューの一覧を提供します。
/// </summary>
public static class SampleCatalog
{
    /// <summary>
    /// 機能カテゴリごとのサンプル一覧を取得します。
    /// </summary>
    public static IReadOnlyList<SampleCategory> Categories { get; } =
    [
        new("コントロール",
        [
            new("Border3D・NumericUpDown", "Border3D のモードを見比べ、NumericUpDown の値、上下限、増分を操作します。", () => new ControlsSample()),
        ]),
        new("コンバーター",
        [
            new("値コンバーター", "入力値を変更し、ライブラリの各コンバーターの変換結果を確認します。", () => new ConvertersSample()),
        ]),
        new("添付プロパティ",
        [
            new("TextBox・MenuItem・XamlIcon", "フォーカス時の全選択、グループ化メニュー、XAML 定義アイコンを試します。", () => new AttachedPropertiesSample()),
        ]),
        new("Behavior・拡張機能",
        [
            new("自動スクロール・InvokeCommand", "ListBox に項目を追加して自動スクロールを確認し、キーイベントをコマンドに渡します。", () => new BehaviorsAndExtensionsSample()),
        ]),
        new("サービス・ヘルパー",
        [
            new("ダイアログ・VisualHelper", "オーナー付きメッセージボックスやパラメーター付きダイアログを開き、Visual ツリー検索を試します。", () => new ServicesAndHelpersSample()),
        ]),
    ];
}
