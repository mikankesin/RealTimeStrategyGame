# CLAUDE.md（ロルピクミン（仮）／Claude Code向けルール）

このUnityプロジェクトは、学校の発表会（2月）向けのゲーム「ロルピクミン（仮）」です。
ディレクターは東（ひがし）。企画はGeminiなど複数のAIと共有しながら進めています。

## 1. 作業を始める前に必ず読むもの

Googleドライブのフォルダ「ロルピクミン」（https://drive.google.com/drive/folders/1PFcHh2YsetYXPvPeMYGMvgGpX4vvQa47）を、次の順に読むこと。

1. `00_README（AIは最初に読む）`：共有のルール
2. `ロルピクミン_ゲーム企画・仕様書`：仕様（【決定】【モック仮案】【未決定】のラベルで確定度を見分ける）
3. `01_決定ログ`：**仕様書と食い違うときは、決定ログの新しい日付の内容を優先する**
4. `03_実装状況`
5. `02_AI提案置き場`：依頼された提案ファイルだけ読む。ここにある案は、決定ログに載るまで「決定」として扱わない

Googleドライブが読めないときは、作業を始めずに東にそう伝えること。

## 2. 一番大事なルール

- **土台のクラスは東が書く。Claude Codeは書き換えない。**
  - 土台は `Assets/_Project/Scripts/Base/` に置く。このフォルダの中のファイルは、作るのも変えるのも東だけ
  - Claude Codeは、土台を継承したクラスや、土台のイベントを受け取るコンポーネントを書く
  - 土台に足りないもの（メソッド・イベント・プロパティ）があれば、書き換えずに「何を足してほしいか」を東に提案する
- **すでにあるファイルを変更するときは、変更する前に東に確認を取る**（自分がこの作業で新しく作ったファイルは除く）
- **依頼された Step の範囲だけ作って止まる。** 次の Step に勝手に進まない
- **コードを書く前に、作るスクリプトの一覧（置き場所・役割・使う土台のイベント）を先に出して止まる。** 東が確認してから書く
- 2026-11-26 に作った旧プロトタイプ（MultiUnitPrototype）は参考として読むだけ。コピーして使わない
- 決めるのは東。仕様にないことを思いついたら、実装せずに提案する

## 3. コードの書き方

Notionの「Unity C# コード規定」に従うこと（https://app.notion.com/p/42c06344a30d819fb343d053c0ff7c9a）。Notionが読めないときは、下の要点に従う。

- 名前：クラス・メソッド・プロパティ・定数は PascalCase、privateフィールドは `_` ＋ camelCase、ローカル変数・引数は camelCase
- bool は `is` / `has` / `can` で始める。イベントは `On〜`、イベントを受け取るメソッドは `Handle〜`
- 省略してよい名前は `rb` `col` `anim` `cam` `sr` `ui` `id` だけ
- 波かっこは次の行。`{ }` は必ず付ける（早期リターンだけ1行で可）。`private` は省略しない。`#region` は使わない
- `var` は右側で型が分かるときだけ
- publicなメソッドには `/// <summary>` を付け、何をするかと「なぜそうしたか」を書く
- 1ファイル1クラス、ファイル名はクラス名と同じ。namespace は `RealTimeStrategyGame.機能名`
- クラスの中の並び順：中の型 → 定数 → `[SerializeField]` → privateな変数 → イベント → プロパティ → Unityのメソッド（Awake → OnEnable → Start → FixedUpdate → Update → LateUpdate → OnDisable → OnDestroy）→ 当たり判定 → publicなメソッド → `Handle〜` → privateなメソッド
- 参照は `[SerializeField]` か `Awake` で取る。`GameObject.Find` は使わない。`Update` の中で `GetComponent` しない
- 数字を直接書かない。複数か所で使う値は ScriptableObject、そのオブジェクトだけの値は `[SerializeField]`
- Unityのオブジェクトに `?.` や `??` を使わない（`if (obj != null)` で書く）。中身が空の `Update` などは消す
- タグは `CompareTag` で比べる

## 4. 作りの方針（決定ログ 2026-12-09 より）

- 進め方は案A：土台は東が新しく書き、AIは継承とコンポーネントで足す
- ロジックと見た目（リング・ライン・HPバーなど）は分ける。見た目は土台のイベントを受け取る別のコンポーネントにする
- イベントの登録は `OnEnable`、解除は `OnDisable` で必ず対にする
- 白箱モックの間は、単色の基本図形と LineRenderer などの仮表示だけを使う
- 仕様書6章のスコープ外（視界・キャラごとの役割差・複数レーン・通信対戦）は作らない

## 5. 環境

- Unity 6000.3.28f1／URP
- 入力：Input System（`com.unity.inputsystem`）
- NavMesh：AI Navigation（`com.unity.ai.navigation`）
- 自分たちが作るものは全部 `Assets/_Project/` の下に置く（`Scripts` `Prefabs` `Scenes` `Materials` など）

## 6. 作業のあと

- Unity MCPが使えるときは、Unityのコンソールでコンパイルエラーが出ていないか確認してから報告する
- 報告には「作った・変えたファイルの一覧」と「東がUnity上でやる作業（コンポーネントの付け方など）」を書く
- Git のコミットとプッシュは東が Sourcetree で行う。Claude Codeはコミットしない
- 作業が終わったら、Googleドライブの `03_実装状況` に書く内容を東に提案する（自分では書き換えない）
