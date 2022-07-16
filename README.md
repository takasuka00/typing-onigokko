# PL2 タイピング鬼ごっこ
2022プロジェクトラーニング G班

## マニュアル 通信系
### デバッグモード
ログイン画面で名前を入力後、**Tabキー**を押すとデバッグモードが有効になる。相手の名前がDebuggerとなっていればOK。
接続中画面になって3秒立つとgame画面に移行する。
### 通常の通信
1. 同じLANに接続していることを確認。
1. PC-Aは先に名前を入力し、Enterキーを押す。PC-Aがサーバを担当する
1. PC-AのIPアドレスを調べる
    * PCのWifi設定などからIPアドレスを取得しておく。
    * UnityのConsoleにもmaking server and wating client...の後にIPアドレスが表示される。
1. PC-Bはプロジェクトフォルダ直下にあるip_text.txtの**1行目**に、上で取得したサーバのIPアドレスを書いておき保存する。
1. PC-Bはログイン画面で後からEnterキーを押す。

## 参考資料
* [Github, プルリクエスト, branch](https://docs.google.com/presentation/d/1EwjQnoqzzYsijrMNEsWGAj54yfQlbr2mvuxrDtKl-Ww/edit#slide=id.gcda03b9aa0_1_1208)
めちゃ長いパワポだが、144~233ページが参考になると思う
* [mixiの新人研修資料 Unity](https://github.com/mixigroup/2021BeginnerTrainingUnityPublic)
* [Unityのguid問題について](https://madnesslabo.net/utage/?page_id=5640)
* [関野君紹介のUnity参考サイト](https://dkrevel.com/makegame-beginner/program-beginner/)

# Unityプロジェクトの管理
~~やってほしいこと~~
~~6/21までに使っていたUnityプロジェクトは破棄する  
このGithubをクローンして全員のguidというものを統一する。~~
missingエラーが出たら下のURLと「6/21時点での問題点？」を読んでみて。
https://madnesslabo.net/utage/?page_id=5640#i-2
https://qiita.com/4_mio_11/items/91ebcdd30398af607373
## 6/21時点での問題点？
各々でUnityプロジェクトを作っていた6/21以前だとみんなのguidが異なっている。そしてその状態でマージするとmissing ~エラーが出る。これは例えば
| | 堀松君の制作部分|岩渕の制作部分|
|---- | ----| ----|
| guid    |  aa1a~  | bb2b~ |  
|メソッド|ユニティちゃんが歩く|ユニティちゃんが転ぶ|
|中身、挙動 | **aa1aの**ユニティちゃんが歩く|**bb2bの**ユニティちゃんが転ぶ|



という状態だとする。堀松くんの「ユニティちゃんが歩くメソッド」は、岩渕側のbb2bのユニティちゃんに繋がらない。逆に「ユニティちゃんが転ぶメソッド」もaa1aユニティちゃんに作用しない。これがmissingということかも？
今は一つのguidに統一したから大丈夫なはずだが。。。
guidは全てのファイル、フォルダに付されるから、同じ問題はこれからも起こりそう。

## 大まかなクラス図
```mermaid
graph LR
  サーバ --相手の操作情報--> 通信
  subgraph Client [クライアント]
    subgraph cb [バックエンド]
      通信 --> ゲームモデル
      入力受付 --自分の操作情報--> ゲームモデル
    end
      ゲームモデル --> 描画フロントエンド
  end

```

## 通信(サーバ)クラス図
* 通信方式はServer-ClientかP2Pか
  - 現時点ではどちらにも対応してるクラス図書いたつもり
* 相手を指定して対戦する機能はいるか 
  - サーバ実装になる
  - ルーム機能
  - アカウント機能
* P2Pを採用した場合、同一LAN、同一ポートなら2人までしかできない？
```mermaid
classDiagram
  class Thread {
    C#のスレッドライブラリ
    +void start()
    -void run() 
  }

  class Receiver {
    +string opponentCommand: 相手の操作情報
    +void makeHost（） ホストコンピュータとしてサーバを建てる()
    +Pair interpretMsg（）: プロトコルに基づいて受信メッセージを解釈する()
    +string receive（）:受信する。スレッドで使う予定()
    +string getName（）:対戦相手の名前を取得する()
    \@Override -void run() 
  }
  Thread <|-- Receiver : extends

  class TelCommunication{
    +string myCommand: 自身の操作情報を記録する変数
    +void send（string s）: 自身の操作情報を送信する。()
    +void sendName（string name）: 自身の名前を送信する()
    +void sendPart（int part） : 自分の役鬼か逃走者か()
    +Sender sender
    +Receiver receive
    +TelCommunication(string myName)
    +string getOpponentName()
  }

```
## 擬似 アクティビティ図
Senderの左、そしてReceiverの右に対戦相手のコンピュータがいるイメージ。
```mermaid
sequenceDiagram
    participant Sender
    participant 描画&Tel
    participant Receiver
    loop 通信確認
      描画&Tel->>描画&Tel: ACKNOWLEDGE
    Note over 描画&Tel: エラー出たら接続失敗表示
    end
    描画&Tel->>Sender: 自分の名前
    Receiver->>描画&Tel: 相手の名前
    Note over 描画&Tel: ゲームスタート
    描画&Tel->>Sender: 自分の操作情報
    Receiver->>描画&Tel: 相手の操作情報
    Receiver->>描画&Tel: 相手の操作情報
    描画&Tel->>Sender: 自分の操作情報 
```
ターン制ゲームではないので必ずしも自分->相手の順でなくて良い。
描画フロントエンド側からはTelCommunicationだけ使えばいい。




### 6月21日ヒアリング
・移動するときにはどういう動きになる？
→クラス図に含まれているので問題なし

・出靴側で人と触れているかを常に確認する

・鬼が人にタッチするのを確認するクラス？メソッド？が必要

・逃げる人の表記は逃走者で統一

・ゲームコントローラーの役割は？
→ゲームマスター的な存在、盤面情報を所持したりなど、オセロクラスにあたるようなもの、出口だったり鬼に捕まったものの受け手

・タイムアウトはどうする？
→相手を永遠に待ちつつづける仕様に

・ボンバーマンのイメージで、視点は固定⇒スーパーボンバーマンRオンライン

### 実装候補
アカウント管理 パスワード、ID
アカウントによるタイピングのランキング 精度、タイム
自動 鬼 (オフライン対戦の実装) CPUのような高度なものではなく、逃げる側に ランダムに動く程度