# Night

A variant where the level goes dark. Each archer lights only a small circle around
them, arrows in flight burn and leave a trail of embers, and an arrow stuck in a wall
keeps a faint glow so you can find it again.

A mod for **FortRise 5** (>= 5.3.3).

## Installation

1. Install FortRise 5 and start the game through `FortRise.exe`.
2. Copy `release/Ebe1.Night` into `<TowerFall>/FortRise/Mods/`.

Settings are under **Options > Mods > Night**. Log lines go to
`<TowerFall>/FortRise/Logs/`.

## Usage

Tick the **Night** variant in the `EBE1 MODS` column of the versus variants screen, or
turn on "Variant activated even when variant is not selected". It applies to every
versus mode, not to Quest, Dark World or Trials, which have their own darkness.

## What the night does

- **The level goes dark.** The game already has a darkness layer, set per tower; the
  variant pushes it to 97 % by default. The Dark Orb still works on top of it.
- **Each archer is a light**, 40 pixels by default (the game gives 50). The game dims
  that light when an archer ducks, so **ducking hides you in the dark**.
- **Arrows in flight are lit** and drop an ember every three frames: a dotted orange
  trail that fades in half a second. You see where a shot came from just after it
  passed.
- **A stuck arrow keeps a small glow**, so arrows lying on the ground can be found.
- **Torches, lanterns, glowing crystals and mushrooms** of the tower stay lit by
  default. Turn them off for a darker night: the object stays, only its light goes.

- **The background goes dark too.** The game only darkens what it paints in its
  foreground (walls, objects, archers); the tower's backdrop is drawn afterwards,
  straight to the screen, and stayed fully lit in every gap of the level. The variant
  paints the backdrop first inside the foreground instead, so the game's own lighting
  covers it: the archers' and torches' halos light it like the walls, and the Dark Orb
  puts it out with the rest. Turn **Dark background** off for the old look.

## Settings

Every setting is also reachable from the variants screen: highlight the **Night** box
and press the left upper shoulder (`Alt2`).

| Setting | Effect |
|---------|--------|
| Variant activated even when variant is not selected | night in every match |
| Darkness (%) | 50 to 100 (default 97); 100 is as dark as the Dark Orb |
| Archer light (pixels) | radius of each archer's light, 15 to 80 (default 40) |
| Torches and lanterns | keep the tower's own lights |
| Arrow trails | the ember trail behind flying arrows |
| Dark background | the tower's backdrop goes dark with the level (default on) |
