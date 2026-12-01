# Wordbound Scene Kit

A modular, cute low-poly kit for building Wordbound's dungeons and the rest hub in Unity, based on the
"Tiny Dungeon: Wordbound" concept board (v3). Everything is generated from code, so there are no model
files to import: the editor builds the meshes, materials and prefabs for you.

![Kit pieces](SceneKit/pieces.png)

> The preview images in this folder were rendered outside Unity from the same mesh code (flat shading,
> no Unity lighting), so colours and lighting in the editor will look a little different and richer.

## Quick start

1. Open the project in Unity 6 (see the main README).
2. Menu **Wordbound → Scene Kit → Create Sample Dungeon Room**. The first time, Unity generates the kit
   (a progress bar runs for a few seconds). Press **Play** and walk around: everything in it is built
   from the kit and is playable (enemies attack, crates break, the door opens).
3. Also try **Create Sample Rest Hub** and **Create Theme Gallery (5 dungeons)**.
4. To build your own scene: **Wordbound → Scene Kit → Kit Palette**.

![Sample rooms](SceneKit/rooms.png)

## The grid

| Rule | Value |
|---|---|
| Cell size | 2 × 2 m. Cell (i, j) is centred on world (2i, 0, 2j). |
| Floor surface | Y = 0 (floor tiles sit just below it) |
| Wall height | 3 m (one storey). Low walls are 1.5 m. |
| Front of a piece | +Z. Characters and hub props face +Z; the game camera looks from −Z, so turn them 180° to face the camera. |
| Wall decorations | Torches, banners and thin walls sit on a **cell edge**; their back is the wall face. |

Snapping modes (set per piece, applied automatically while you move pieces):

- **Cell**: floor tiles, wall blocks, doorways, rune circles snap to cell centres.
- **Edge**: thin walls, torches, banners snap to cell edges.
- **Half**: crates, pillars, plants, props snap to the 1 m half-grid.
- **Free**: characters, enemies, candles, grass: no snapping.

Rotation always snaps to 90°. Turn auto snap off with **Wordbound → Scene Kit → Auto Snap** (or the
checkbox in the palette). **Snap Selection to Grid** fixes pieces that were placed by hand.

## Kit Palette window

**Wordbound → Scene Kit → Kit Palette**

- Pick a **theme** at the top, then a category and a piece.
- **Click** in the Scene view to place it. The piece stays selected so you can keep clicking.
- **Shift + drag** paints a line (floors, walls).
- **Ctrl/Cmd + click** erases the kit piece under the mouse.
- **R** rotates 90° (Shift+R the other way). **[** and **]** change the floor level (3 m storeys).
- **Esc** stops placing.
- Torches, banners and thin walls: hover the floor next to a wall, close to the wall. They stick to the
  nearest edge and face the cell the mouse is in.
- **Re-theme selection** repaints the selected pieces with the chosen theme (a whole room at once works).
- **Fill floor here** lays a rectangle of floor tiles around the Scene view centre.

Placed pieces are grouped under a **Kit Room** object by category.

## Building rooms from text

Rooms can be written as text, one character per cell, top line = north. Create one with
**Wordbound → Scene Kit → New Room Layout Asset** (or Assets → Create → Wordbound → Room Layout), type
the map, choose a theme and press **Build Room in Open Scene** in the Inspector.

```
#T###B##T##B###T#
#.p...........p.#
#...w..c.c..w...#
#.......E.......#
T..C....,....C..T
#...e.......e...#
#.cc....x....cc.#
#.......~.......#
B..w..P...P..w..B
#....e.....e....#
#.k.....,.....l.D
#...c...@...c...#
#.p...........p.#
hhhhhhhhhhhhhhhhh
```

| Char | Piece | Char | Piece |
|---|---|---|---|
| `#` | wall block | `h` | low wall (use it for the south edge so the camera can see in) |
| `T` | wall + torch (faces the room) | `B` | wall + banner |
| `D` | doorway + door | `A` | open archway |
| `c` | cover wall (2 m) | `C` | cover block (1 m) |
| `.` | floor tile | `,` | cracked floor tile |
| `:` | wooden floor | `~` | pool (water, lava in Lava Canyon) |
| `^` | stairs (rise to the north) | `=` | raised platform |
| `P` | pillar | `u` | rubble |
| `b` | brazier | `g` | glow crystal |
| `p` | potted plant | `d` | theme decor (mushrooms, urn, lava rock, coral, rune circle) |
| `r` | square rug (tiles into a carpet) | `o` | round rug |
| `l` | barrel | `f` | healing fountain |
| `L` | bookshelf (backs onto a wall) | `R` | reading desk |
| `S` | shop counter (backs onto a wall) | `Q` | pet station (backs onto a wall) |
| `s` | sofa | `n` | Contract Demon |
| `w` | theme crate | `x` | XP box |
| `k` | word chest | `@` | player start |
| `e` | theme minion | `E` | theme elite |
| `K` | theme boss | space | nothing |

Theme-dependent characters:

| Theme | `w` crate | `e` minion | `E` elite | `K` boss | `d` decor |
|---|---|---|---|---|---|
| Purple Keep (hub) | wood | slimes (4 kinds) | horned brute | Slime King | potted plant |
| Grass Cave | wood | slimes (4 kinds) | gold slime | Slime King | mushrooms |
| Ruin Temple | stone | cat rogue | horned brute | Brute Chief | urn |
| Lava Canyon | reinforced / gold | dragonkin | earth wyrm | Elder Wyrm | lava rock |
| Sunken Temple | coral / frozen | octo, sea biter | sea biter | Kraken | coral |
| Demon Fortress | infernal / crystal | imp | dragonkin | Demon Lord | rune circle |

## Themes

![The five dungeon themes](SceneKit/themes.png)

Every environment piece exists in six themes (prefab variants share one mesh and swap materials):
**Purple Keep** (rest hub / default dungeon), **Grass Cave** (Slime Dungeon), **Ruin Temple** (Beastfolk),
**Lava Canyon** (Dragon Highlands), **Sunken Temple** (Sunken Ruins) and **Demon Fortress** (Infernal Realm).
Lights in torches, braziers, crystals and the fountain take the theme's glow colour.

Crates and creatures keep their own colours in every theme.

## What's in the kit (71 pieces)

| Category | Pieces |
|---|---|
| Floors | floor tile, cracked tile, wooden floor, raised platform, stairs, pool |
| Walls | wall block, low wall, thin wall, corner post, cover wall, cover block, doorway arch, wooden door (opens when you walk up) |
| Structure | pillar, broken pillar, rubble |
| Lights | wall torch, brazier, candles, glow crystal (all with flickering point lights) |
| Decor | banner, potted plant, barrel, rug, round rug |
| Rest hub | healing fountain (heals), bookshelf + reading desk (Word Records), shop counter, pet station, sofa |
| Theme decor | mushrooms, grass tuft, temple urn, lava rock spire, coral, seaweed, rune circle |
| Crates | wood, stone, reinforced, coral, infernal, crystal, frozen, gold, XP box, word chest (all breakable, drop XP/items) |
| Characters | wizard (player look), little dragon pet, spirit fox pet, Contract Demon (working NPC) |
| Enemies | slime, ice/fire/poison/gold slime, Slime King, horned brute, cat rogue, Brute Chief, dragonkin, earth wyrm, Elder Wyrm, sea biter, octo, Kraken, imp, Demon Lord |
| Markers | player start |

Enemy stand-ins carry working gameplay (Health, EnemyBrain with attack words that have castable
antonyms), so a room is playable as soon as it has a **Kit Scene** object and a **Player Start**. The
stand-ins are placeholders: when real models arrive, replace the child `Mesh` object of the prefab and
keep the components on the root.

## Making a scene playable

A scene needs a **Kit Scene** object (the sample scenes and Room Layout assets add one). On Play it
spawns the wizard at the Player Start, the pet, the follow camera and the HUD. Its Inspector lets you
swap the wizard and pet looks.

## Changing the kit

- **Colours**: edit the hex values in `Assets/Wordbound/Scripts/Runtime/Kit/KitPalette.cs` and run
  **Wordbound → Scene Kit → Rebuild Kit Assets**, or tweak the generated materials in
  `Assets/Wordbound/Kit/Generated/Materials/<Theme>/` directly (a rebuild resets those tweaks).
- **New pieces**: add a recipe in one of the `KitCatalog.*.cs` files (shapes are bevelled boxes, prisms,
  cones, blobs, rings and rocks from `LowPolyBuilder`), then rebuild.
- **Generated files** live in `Assets/Wordbound/Kit/Generated` and `Assets/Wordbound/Kit/Prefabs`. They
  are rebuilt from code, so you can delete them and run **Build Missing Kit Assets** any time.

## Tips

- The kit works in the Built-in render pipeline (Standard shader). If you switch to URP, rebuild the kit
  and it will use URP Lit.
- Rooms have many torch lights. In the Built-in pipeline raise **Project Settings → Quality → Pixel Light
  Count** to 8 or more, or bake lighting, so all torches light the floor.
- Use low walls (`h`) on the south side of rooms so the top-down camera can see inside.
- Pieces are marked Batching Static (except crates, doors and creatures) to keep draw calls low.
