# Design log: problems and solutions

This page explains how the tray got from an idea to its final shape, and the problems we solved along the way.

## The goal

Add a big flat tray under the desk to hold extra paper and similar things. It had to:

- roll out and back in,
- use a simple mechanism,
- have a comfortable handle.

---

## 1. Measuring the desk

**Problem:** The only references were a phone video of the desk's underside and an Onshape model of the desk board.

**Solution:** I pulled still frames out of the video to see where there was room underneath. I took the exact sizes from the Onshape model: a board 17.5 in × 28.75 in, 0.25 in thick. Everything in the design is placed relative to the board's front edge and its center line, so the tray always lines up with it.

## 2. Picking the mechanism

**Problem:** It had to be easy to use and easy to make. Metal ball-bearing drawer slides are smooth, but they cost money, have to be lined up exactly, and add height.

**Solution:** I used a **lip-in-slot** slide:

- Two rails screw to the desk's underside, with three screws each (0.17 in holes, for #8 wood screws).
- Each rail has a long slot. A thin lip along each side of the tray rides in that slot.
- A **stop block** screws to the desk between the rails. A small tab on the tray's back wall hits it after **9.25 in** of travel, so the tray can't fall out.
- When the tray is closed, the front panel rests against the rail ends, so it can't be pushed in too far.

There are no moving parts besides the tray itself.

## 3. A comfortable handle

**Problem:** A plain flat edge or a small knob is awkward to grab from under a desk.

**Solution:** A round bar, 0.875 in across and 7 in long, sits on two round posts. Your whole hand fits around it, like a towel bar.

## 4. Too tall

**Problem:** The first version was about 3.1 in tall. It got in the way of your legs and looked bulky.

**Solution:** I cut the overall height to **2 in**. Paper still lies flat in a 1.5 in deep tray.

## 5. Sharp edges

**Problem:** The square corners of the box could cut or scrape you.

**Solution:** Every edge got rounded: about 1/8 in (0.12 in) on the tray and 0.04 in on the rails and stop block.

## 6. You could see it

**Problem:** The tray and handle stuck out past the front of the desk.

**Solution:** I moved the whole thing back. When it's closed, even the end of the handle sits about 0.25 in behind the desk's front edge, so it's hidden unless you look under the desk.

## 7. Too wide

**Problem:** At 21.3 in wide, the tray took up most of the space under the desk.

**Solution:** I narrowed it to about **15 in**. The rails and stop block moved in to match.

## 8. Joints looked like separate pieces

**Problem:** Each piece (walls, lips, front panel, handle posts, bar) was rounded on its own and *then* glued together. The rounded corners ran into each other, so the tray looked like a pile of blocks stuck together, not one object.

**Solution:** I changed the order: **join all the pieces into one solid first, then round every edge at once.** Now the corners curve into each other. The handle posts flow into the front panel and the bar, and the lips blend into the walls.

The rails and stop block stay as separate parts on purpose. The tray has to slide in the rails, and the stop block goes on after the tray is installed.

## 9. Every desk is different

**Problem:** The tray was sized for one desk. Other people have different desks and want a different size of tray.

**Solution:** The website now has a customizer:

- **Tray sizes:** width, depth, height, pull-out distance, handle width, how far it sits back from the edge, and a left/right shift. The 3D model rebuilds as you type.
- **Your desk:** type in its width, depth and top thickness, or **upload a 3D model of your desk** (STL, OBJ, GLB or GLTF). The desk is drawn see-through so you can see the tray underneath. Buttons let you fix the units, which way is up, and which side is the front.
- **Fit check:** a warning shows if the rails run off the back of the desk or the tray is wider than the desk.
- **Download:** a zip with watertight STL files for your exact size, an Onshape script with your numbers, and install measurements.

The pull-out distance is capped at the tray depth minus 3.75 in, so the stop block always catches the tray before it comes out of the rails.

The website builds the parts with [Manifold](https://github.com/elalish/manifold), a geometry library that always produces watertight meshes, so the STL files print without repair.

## 10. Organizing what's in the tray

**Problem:** A plain tray turns into a pile. People who use [Gridfinity](https://gridfinity.xyz/) storage bins wanted the tray to hold them neatly.

**Solution:** A **Gridfinity** switch on the website:

- You pick the grid, for example 8 columns × 7 rows. The tray's width and depth are then worked out for you: whole 42 mm squares plus 0.5 mm of play, inside 0.25 in walls.
- A standard Gridfinity baseplate is built into the tray floor. Each pocket has the usual 0.7 / 1.8 / 2.15 mm profile, so any standard bin clicks in.
- The site tells you the tallest bin that fits (in 7 mm units). That height leaves clearance under the stop block when the tray slides in.
- Sample bins show in the 3D view, and the view swings above the tray so you can see them.
- The download also includes a separate baseplate STL, for anyone building the tray a different way, such as from wood.

## 11. Buttons that feel like buttons

**Problem:** The buttons on the site didn't respond when you pointed at or clicked them.

**Solution:** They now lift up and grow slightly when the pointer is over them, and press down when clicked. This also works with the "Reduce motion" setting on: the change is instant, without the animation.

---

## Problems inside Onshape

These were problems with writing the model's code, not with the tray itself:

| Problem | Fix |
|---|---|
| A helper function named `box` wouldn't compile | `box` is a reserved word in FeatureScript, so I renamed it `mkBox` |
| Sphere-shaped handle ends failed a precondition | Used a fillet on the bar's ends instead |
| An empty Feature Studio got saved by mistake and broke the rebuild | Now I check that the code is all there before saving |
| Rounding failed on some edge combinations | Tries 0.12 in first and falls back to 0.06 in |

## Building it

1. 3D print the STL files, or cut them from wood using the sizes in this log. A tray this size may need to be printed in pieces, or made from thin plywood.
2. Screw the two rails under the desk with #8 screws. Use the tray itself as a spacer so the rails end up parallel.
3. Slide the tray's lips into the slots from the front.
4. With the tray pushed all the way in, screw the stop block to the desk, centered between the rails, with its front face 2.5 in behind the rails' front ends. The tray's back tab hits it when the tray is pulled out 9.25 in.
