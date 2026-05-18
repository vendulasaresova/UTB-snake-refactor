# Snake — Clean Code Refactoring

**Autor:** Bc. Vendula Šarešová  
**Předmět:** Godot / Programovací metodiky — FAI UTB  

## O projektu

Tento repozitář obsahuje refaktorovanou verzi [klasické C# Snake hry](https://codereview.stackexchange.com/questions/127515/first-c-program-snake-game), původně napsané jako začátečnický projekt.

Refaktoring byl proveden podle principů knihy **Clean Code** (Robert C. Martin) s důrazem na:

- **Smysluplná pojmenování** — žádné `hoofd`, `xposlijf`, `gameover = 1`
- **Malé třídy s jednou odpovědností** — každá třída dělá jednu věc
- **Decoupling logiky od GUI** — `SnakeGame` neví nic o konzoli; `ConsoleRenderer` neví nic o herní logice
- **Rozhraní místo závislostí** — `ISnakeRenderer` umožňuje vyměnit konzoli za jiný renderer bez dotyku logiky
- **Žádné magické hodnoty** — konstanty místo `"RIGHT"`, `1`, `500`

## Architektura

```
SnakeGame          — čistá herní logika (žádné Console.*)
  Position         — immutable record struct pro souřadnice
  Direction        — enum místo string "UP"/"DOWN"...
  GameState        — enum místo int gameover

GameLoop           — orchestrace: timing, input, tick, render
  závislost pouze na ISnakeRenderer (interface)

ConsoleRenderer    — VEŠKERÝ Console kód je tady
  implementuje ISnakeRenderer

ConsoleInputHandler — překlad kláves → Direction
```

## Klíčové rozhodnutí: decoupling GUI

Původní kód měl vše v jedné metodě `Main` — herní logiku, kreslení i vstup promíchané dohromady. Refaktorovaná verze odděluje tyto vrstvy tak, že:

- `SnakeGame` lze testovat unit testy bez jakékoliv konzole
- `ConsoleRenderer` lze vyměnit za jiný renderer (WinForms, Raylib, ...) beze změny logiky
- `GameLoop` závisí na rozhraní `ISnakeRenderer`, ne na konkrétní třídě

## Spuštění

```bash
cd Snake
dotnet run
```

Vyžaduje .NET 8+.
