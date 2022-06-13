# PL2
2022プロジェクトラーニング G班

```mermaid
graph LR
  classDef default fill: #fff,stroke: #333,stroke-width: 1px;
  style Client fill: #fff,stroke: #333,stroke-width: 1px;

  サーバ --相手の操作情報--> 通信
  subgraph Client [クライアント]
    subgraph cb [バックエンド]
      通信 --> ゲームモデル
      入力受付 --自分の操作情報--> ゲームモデル
    end
      ゲームモデル --> 描画フロントエンド
  end

```






```mermaid
stateDiagram-v2
[*] --> Still
Still --> [*]
Still --> Moving
Moving --> Still
Moving --> Crash
Crash --> [*]
```
### mermaidクラス図テスト
```mermaid
 classDiagram
      Animal <|-- Duck
      Animal <|-- Fish
      Animal <|-- Zebra
      Animal : +int age
      Animal : +String gender
      Animal: +isMammal()
      Animal: +mate()
      class Duck{
          +String beakColor
          +swim()
          +quack()
      }
      class Fish{
          -int sizeInFeet
          -canEat()
      }
      class Zebra{
          +bool is_wild
          +run()
      }
```

### mermaid画面遷移図テスト
```mermaid
graph LR
  classDef default fill: #fff,stroke: #333,stroke-width: 1px;
  style funcA fill: #fff,stroke: #333,stroke-width: 1px;
  style funcB fill: #fff,stroke: #333,stroke-width: 1px;
  style funcC fill: #fff,stroke: #333,stroke-width: 1px;
  style funcD fill: #fff,stroke: #333,stroke-width: 1px;
  style header fill: #fff,stroke: #333,stroke-width: 1px;

  ログイン--ID/パスワード認証-->メニュー

  メニュー-->機能A-1
  メニュー-->機能B-1
  メニュー-->機能C-1
  メニュー-->機能D-1

  subgraph funcA [機能A]
    機能A-1
  end

  subgraph funcB [機能B]
    機能B-1-->機能B-2
  end

  subgraph funcC [機能C]
    機能C-1-->機能C-2
    機能C-1-->機能C-3
  end

  subgraph funcD [機能D]
    機能D-1-->機能D-2-->機能D-3
  end

  subgraph header [ヘッダ]
    設定
    ログアウト
  end
```

### タイピング鬼ごっこ
出現するアルファベットは
意味のある並びつまり単語になるように
ランダムなアルファベットならばたいぴんぐこうじょうになるのか

### 花
普段遣いしているスマホであることw検知できるように。サブスマホでズルできる
他アプリが通信しているかをAndroidで確認。
デジタルデトックス
