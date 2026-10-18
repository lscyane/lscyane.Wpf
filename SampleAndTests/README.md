# SampleAndTests

この WPF アプリケーションは、`lscyane.Wpf` の機能を手動で確認・調整するためのサンプルカタログ兼開発ホストです。自動テストとは分離しており、コントロールや添付プロパティ、Behavior の動作確認、新機能の試作に使用します。

## サンプルの追加方法

1. `Samples/` 以下に `UserControl` を追加します。操作が必要な場合はコードビハインドも追加します。
2. `SampleCatalog.cs` の該当カテゴリに `SampleEntry` の生成処理を追加します。
3. 機能ごとにビューを分け、可能な限り操作して動作を確認できるようにします。

`MainWindow` はカテゴリナビゲーションと表示先の管理だけを担当します。機能の UI や操作処理は個別のサンプルビューに実装してください。自動テストは別プロジェクトの `lscyane.Wpf.Test` に追加します。

## 現在の収録機能

- コントロール: `Border3D`、`NumericUpDown`
- コンバーター: bool、Visibility、進捗状態、文字列、GridLength、値をそのまま返すコンバーター
- 添付プロパティ: TextBox の全選択、グループ化メニュー、`XamlIcon`
- Behavior／拡張機能: `ItemsControlAutoScroll`、`InvokeCommand`
- サービス／ヘルパー: `DialogService`、`OwneredMessageBox`、`VisualHelper`
