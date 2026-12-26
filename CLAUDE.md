# ship-ship (working title)

A mobile 3D trading game. You start with the smallest ship, sail between islands, buy goods where they are
cheap and sell them where they are expensive.

- Engine: Unity 6000.7.1f1 (6.7 LTS), Universal Render Pipeline, C#
- Platforms: Android first, then iPhone. Maybe PC later.
- Team: three people. This is a shared project, so keep code easy for the others to read.
- Tasks are on our Trello board, not in this file.

## Current status

Update this section at the end of every session.

- [x] Empty Unity project and Git repo
- [x] Unity CLI, Pipeline package and Unity plugin for Claude Code
- [ ] First version (below)
  - [x] Sea and the first 2 islands
  - [ ] The other 3 islands
  - [x] Ship with on-screen wheel and throttle, follow camera, landscape only
  - [x] Docking and leaving with a button
  - [ ] Buy and sell screen
  - [ ] Prices that react
  - [ ] Test on an Android phone

The finished parts are on `feature/docking`, not merged into `main` yet. So far they are only tested in the
Unity editor.

## First version: keep it this small

5 islands, 3 items, 1 ship:

1. A simple sea with 5 islands and docks. Build and test the first 2 islands first, then add the other 3
2. Steer the ship with a wheel (left) and a throttle (right), camera behind the ship
3. Dock with a button when close to a dock
4. Buy and sell screen: items, prices, gold, cargo space
5. Prices react: each island has stock, low stock means a high price, stock slowly recovers
6. Test it on an Android phone

Simple shapes are fine. An earlier Unity Spark prototype is the visual reference. It can't be exported,
so everything is rebuilt here.

## Not decided yet: ask, don't assume

- Is the fun mostly in sailing or in outsmarting the market?
- Online or offline. Build the first version offline.
- Final name, items, islands and prices
- Bigger ships, docks, companies, ads and purchases. These come after the first version.

## How to work with us

- Explain first, then code. Say what a change does and why.
- One small step at a time. Stop and wait for a yes before the next one.
- Follow instructions literally. If something is unclear, ask.
- Write natural code. Don't over-engineer unless told so.
- Don't add packages, plugins or paid assets without asking.

## Rules

- Everyone uses the exact same Unity version. Never upgrade it without the whole team agreeing.
- Move, rename and delete assets inside Unity, so the `.meta` files stay correct. Always commit `.meta` files.
- Two people should not edit the same scene at the same time. Unity scenes are very hard to merge.
- Never commit `Library/`, `Temp/` or build files.
- Commit before changing scenes or prefabs through the editor.
- Don't commit or push unless asked.
- Keep it mobile friendly: touch controls, buttons inside the safe area, light graphics.
- Any plugin must support both Android and iOS.
- Keep prices, items and islands as data that designers can change without touching code.

## Git

- Repo: https://github.com/safakaydn/ship-ship (private, Git LFS is on)
- `main` should always open and run. Use `feature/...` branches for work.
- Commit messages: a short title, then a few lines on what changed and why.
