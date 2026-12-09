# Credits – The Tunnel Walk

**Wersja:** 0.0.1 (2026)

## Ramy projektu
Projekt zaliczeniowy z przedmiotu **„Projektowanie gier w środowisku Unity”**  
Wydział Matematyki i Informatyki UWM w Olsztynie  
Prowadzący: dr Piotr Jastrzębski · rok akad. 2026/2027

---

## Autorzy

| Osoba | Rola |
|---|---|
| Maciej Milewski | muzyka, efekty dźwiękowe, menu gry, jumpscare |
| Jacek Nowak | level design, logika gry |

---

## Rejestr zasobów zewnętrznych

| Zasób | Ścieżka w projekcie | Autor | Źródło | Licencja | Obowiązki | Zmiany | Data korzystania |
|---|---|---|---|---|---|---|---|
| Damaged Plaster (4K) | `Assets/Textures/damaged_plaster_4k.blend` | Amal Kumar | https://polyhaven.com/textures (https://polyhaven.com/a/damaged_plaster) | CC0 1.0 | brak (podano z grzeczności) | – | 2026-10-13 |
| Metal Plate (4K) | `Assets/Textures/metal_plate_4k.blend` | Rob Tuytel | https://polyhaven.com/textures (https://polyhaven.com/a/metal_plate) | CC0 1.0 | brak (podano z grzeczności) | – | 2026-10-13 |
| Rusty Metal Grid (4K) | `Assets/Textures/rusty_metal_grid_4k.blend` | Amal Kumar | https://polyhaven.com/textures (https://polyhaven.com/a/rusty_metal_grid) | CC0 1.0 | brak (podano z grzeczności) | – | 2026-10-13 |
| Worn Mossy Plasterwall (4K) | `Assets/Textures/worn_mossy_plasterwall_4k.blend` | Amal Kumar | https://polyhaven.com/textures (https://polyhaven.com/a/worn_mossy_plasterwall) | CC0 1.0 | brak (podano z grzeczności) | – | 2026-10-13 |
| Lacquered Cherry Wood (4K) | `Assets/Textures/lacquered_cherry_wood_4k.blend` | Janelle van Heerden & Rico Cilliers | https://polyhaven.com/textures (https://polyhaven.com/a/lacquered_cherry_wood) | CC0 1.0 | brak (podano z grzeczności) | – | 2026-10-14 |
| Concrete Footsteps | `Assets/Audio/footsteps.mp3` | freesound_community (użytkownik serwisu Pixabay) | https://pixabay.com/sound-effects/film-special-effects-concrete-footsteps-6752/ | Pixabay Content License | brak (podano z grzeczności) | – | 2026-12-09 |
| DemonicFont | `Assets/Resources/DemonicFont.ttf` | Microsoft Corporation | Windows OS Fonts | Copyright Esselte Corporation 1997. Portions Copyright Microsoft 1997. | dołączyć treść licencji | – | 2026-11-12 |
| LiberationSans | `Assets/TextMesh Pro/Fonts/LiberationSans.ttf` | Red Hat, Inc. / Google | https://github.com/liberationfonts/liberation-fonts | SIL OFL 1.1 | dołączyć treść licencji (`Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`) | konwersja do TMP SDF | 2026-10-14 |
| Pakiety Unity (`Input System` 1.20.0, `Universal RP` 17.6.0, `UGUI / TextMesh Pro` 2.6.0, `Visual Scripting` 1.9.12) | `Packages/manifest.json` | Unity Technologies | https://unity.com | Unity Companion License | zgodnie z licencją Unity | – | 2026-10-14 |

---

## Praca własna

### Maciej Milewski
- **Muzyka i efekty dźwiękowe:**
  - `Assets/Audio/MainMenuTheme.wav` (2026-12-05)
  - `Assets/Audio/JumpscareScream.wav` (2026-10-28)
  - `Assets/Audio/CollectCube.wav` (2026-11-26)
- **Animacja i model jumpscare:**
  - `Assets/Video/JumpscareAnim.mp4` (2026-10-28)
  - `Assets/JumpscareGoingToPlayer.fbx` (2026-10-28)
- **Menu gry, UI i skrypty:**
  - `Assets/GameOverScreen.png` (2026-10-28)
  - `Assets/Scripts/MainMenu.cs`, `Assets/Scripts/JumpscareMove.cs`

### Jacek Nowak
- **Logika gry:**
  - `Assets/Scripts/CorridorEncounter.cs`, `Assets/Scripts/CorridorGroundEntry.cs`, `Assets/Scripts/CorridorLevelDisplay.cs`, `Assets/Scripts/LevelTextTrigger.cs`, `Assets/Scripts/LevitatingRotatingCube.cs`, `Assets/Scripts/PaintingColorManager.cs`, `Assets/Scripts/PlayerMovement.cs`, `Assets/Scripts/VictoryScreen.cs`
- **Level design i scena gry:**
  - `Assets/Scenes/TheTunnelGameScene.unity`
  - Prefaby w `Assets/Prefabs/` (`BrickWall.prefab`, `Corridor.prefab`, `CorridorCorner.prefab`, `EnemyCube.prefab`, `FinalCorridor.prefab`, `LevitatingRotatingCube.prefab`, `Painting.prefab`)
  - Materiały w `Assets/Materials/`
- **Menu gry, UI i skrypty:**
  - `Assets/Images/MainMenuBackground.png` (2026-12-09)
  - `Assets/Scripts/PauseMenu.cs`

---

## Narzędzia AI

| Narzędzie | Do czego | Zakres | Okres korzystania |
|---|---|---|---|
| Google Antigravity | generowanie kodu obsługi losowych kolorów `Painting` oraz ich porównywania, lewitująca kostka | `Assets/Scripts/PaintingColorManager.cs`, fragmenty `Assets/Scripts/CorridorEncounter.cs`, `Assets\Scripts\LevitatingRotatingCube.cs` (kod przejrzany i zweryfikowany przez autora) | 2026-10-14 – 2026-11-26 |

Nie użyto AI do tworzenia muzyki, efektów dźwiękowych, grafik, animacji ani level designu.

---

## Silnik i narzędzia
- **Silnik:** Unity 6 (`6000.6.3f1`)
- **Narzędzia:** FL Studio, Blender

---

## Assety płatne (nie ma ich w repozytorium – `.gitignore`)
- brak
