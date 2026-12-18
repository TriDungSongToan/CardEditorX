# Script Support

**Script Support** は、Yu-Gi-Oh! Card Game Engine に関連するカード、カードスクリプト、Scrapi Books、その他のリソースに関する情報をユーザーが参照・閲覧できるように設計されたリファレンスライブラリです。

プロジェクトのセットアップおよびビルド方法については、[Script Support README](../../../../../ScriptSupport/README.md) を参照してください。

機能および設定に関する詳細なガイドについては、[Script Support User Guide](../../../../../ScriptSupport/Docs/UserGuide/Japanese/GettingStarted.md) を参照してください。

## Overview

![Script Support](../../../Images/Japanese/Windows/ScriptSupport/ScriptSupport.png)

Script Support は、以下の2つの動作モードに対応しています。

- Standalone Mode: Script Support を独立したアプリケーションとして実行します。
- Embedded Mode: CardEditorX 内の統合モジュールとして Script Support にアクセスします。

どちらのモードでも同じリファレンスリソースにアクセスでき、同様の機能を利用できます。そのため、ユーザーは自身の作業スタイルに最適な環境を選択できます。

## Embedded Mode

Script Support は、Embedded Mode で CardEditorX から直接アクセスできます。

Script Support を開くには、以下のメニューに移動してください。

```
Menu → Window → Script Support
```

Script Support は、CardEditorX のメインウィンドウ内にフローティングウィンドウとして表示されます。これにより、メインアプリケーションを離れることなく、Script Support の機能を利用できます。

## Troubleshooting

CardEditorX と Script Support は、それぞれ異なる .NET ランタイム上で構築されています。

- CardEditorX は .NET Framework 4.8.1 を使用しています。
- Script Support は .NET 8 を使用しています。

Script Support を Embedded Mode で実行する場合、異なる2つのランタイム上で構築されたコンポーネントを統合することで、理論上、ユーザーインターフェースの操作に関する問題が発生する可能性があります。

想定される問題には、以下のようなものがあります。

- Focus Management: Script Support と CardEditorX を切り替える際に、ウィンドウのフォーカスが期待どおりに動作しない場合があります。

- Keyboard Input: キーボードイベントが期待どおりに処理または転送されない場合があります。

- Mouse Input: 埋め込みインターフェース内でのマウス操作が予期しない動作をする場合があります。

- Window Interaction: 埋め込みウィンドウをアクティブにしたり操作したりする際に、予期しない動作が発生する場合があります。

これらの潜在的な問題については、開発およびテストの各プロセスを通じて慎重に検討し、対策を講じています。現在のリリースでは、前述の問題は報告されていません。

Embedded Mode の使用中に予期しない動作が発生した場合は、問題を再現するための具体的な手順を添えてご報告ください。

---

Previous:

[← Code Editor](./CodeEditor.md)

[← Getting Started](../GettingStarted.md)
