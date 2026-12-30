# Rupture Zone

Rupture32 is the editable 32 by 32 sheet. RuptureZone is the separate isometric edition with 64 by 32 footprints and extra vertical space. Export the latter to Assets/Art/RuptureZone to update the game sprites. Use the existing Grid, 32 pixels per unit. Preserve the PNG metadata.

Rows 1 through 3 contain asphalt, concrete and stone. Each group of four progresses from ordinary terrain through hairline faults and blight to fully ruptured terrain.

Rows 4 through 6 transition asphalt, rows 7 through 9 concrete, rows 10 through 12 stone. Within each set, Shift0 blends ordinary to hairline, Shift1 hairline to blight and Shift2 blight to ruptured.

Pick the corners that have advanced to the next stage. Add 1 for upper left, 2 for upper right, 4 for lower right and 8 for lower left on the square sheet. These correspond to left, top, right and bottom points on the Unity diamond. The sum is the last number in the tile name. Make adjacent tiles agree at shared corners. Use 0 and 15 for solid fills. RuptureIndex.csv lists Unity frame positions.

Paint rows 13 through 16 on separate overlay Tilemaps. Faults use the side values 1 north, 2 east, 4 south and 8 west on the square sheet. The final rows contain crystals, dark growth and residue. Red highlights are painted pixels with no light component. No collision or automatic terrain rules are added.
