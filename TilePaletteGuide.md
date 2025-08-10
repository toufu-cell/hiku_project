# Tile Palette 使い方ガイド

## Tile Paletteウィンドウの各部分説明

### 上部ツールバー
- 🖌️ **Brush Tool** (ブラシツール) - タイルを描画
- 🪣 **Fill Tool** (塗りつぶしツール) - 範囲を一括塗りつぶし
- 📦 **Box Fill Tool** (矩形塗りつぶし) - 四角形範囲を塗りつぶし
- ✏️ **Picker Tool** (スポイトツール) - 既存のタイルを選択
- 🗑️ **Eraser Tool** (消しゴムツール) - タイルを削除
- 🔄 **Move Tool** (移動ツール) - タイルを移動

### Active Tilemap ドロップダウン
- ここで描画先のTilemapを選択します
- 例: "Floor", "Walls", "Objects"

## 手順詳細

### 1. ブラシツールを選択
- Tile Paletteウィンドウの上部にある **筆のアイコン（Brush Tool）** をクリック
- アイコンが選択状態（ハイライト）になることを確認

### 2. 描画するタイルを選択
- Tile Paletteウィンドウのグリッド部分で、使いたいタイル（例：白い四角のFloorTile）をクリック
- 選択されたタイルが枠で囲まれます

### 3. 描画先のTilemapを選択
#### 方法A: Active Tilemapドロップダウンを使用
1. Tile Paletteウィンドウの「Active Tilemap」ドロップダウンをクリック
2. リストから「Floor」を選択

#### 方法B: Hierarchyから直接選択
1. Hierarchyウィンドウで `Grid > Floor` をクリックして選択
2. Floorオブジェクトが選択されている状態になる

### 4. Scene Viewで描画
1. **Scene View**ウィンドウに移動（Gameビューではない！）
2. Scene Viewの右上の「2D」ボタンがオンになっていることを確認
3. グリッドが表示されているはず（表示されない場合は、Scene View上部のGizmosをオン）
4. マウスをScene View上で動かすと、半透明のプレビューが表示される
5. **クリック**で1マス描画、または**クリック＆ドラッグ**で連続描画

### 5. 壁を描画
1. Tile Paletteで「WallTile」（濃いグレーのタイル）を選択
2. Active Tilemapを「Walls」に変更、またはHierarchyで`Grid > Walls`を選択
3. Scene Viewで壁を配置したい場所をクリック

## トラブルシューティング

### 描画できない場合のチェック項目
- [ ] Scene Viewが2Dモードになっているか
- [ ] 正しいTilemapが選択されているか（Active Tilemap確認）
- [ ] Tile Paletteでタイルが選択されているか
- [ ] ブラシツールが選択されているか
- [ ] Scene ViewでGizmosがオンになっているか

### グリッドが見えない場合
1. Scene View上部のGizmosボタンをクリック
2. ドロップダウンから「Grid」にチェックを入れる