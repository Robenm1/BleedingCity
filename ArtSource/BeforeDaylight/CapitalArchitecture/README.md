# CapitalArchitecture / Isometric edition

Use a Unity Isometric grid with cell size (2, 1, 0), 32 pixels per unit and a uniform grid scale of 3 in GameScene. Each 64 by 96 frame has a 64 by 32 diamond at its base. The pivot is 16 pixels above the lower edge. Keep transparent padding on export.

Rows 1–4 (ashlar, brick, concrete panels, stripped plaster)
Columns 1–4 are plain and distressed wall bays, 5–10 are single and paired windows, 11–16 are entrances. Each row shares cornice and foundation heights.

Rows 5–6 (brick and concrete ruins)
Use columns 1–4 to end a run on the right, 5–8 to end it on the left, 9–12 for notches and 13–16 for low remnants.

Rows 7–8 (brick and concrete partitions)
Use the number after Partition to connect walls. Add north 1, east 2, south 4 and west 8. For example, 3 turns north to east, 5 runs vertically and 10 runs horizontally.

Rows 9–11 (slate roofs)
Use the same side values plus northeast 16, southeast 32, southwest 64 and northwest 128. Count a diagonal only when both adjacent sides connect. Omit a diagonal for an inset corner. Slate_255 is solid fill. The last tile is a roof breach.

Row 12 contains four variants each of parquet, checkerboard, screed and exposed joists.
Row 13 contains stairs in four rotations, with four damage levels per direction.
Row 14 contains fluted, concrete, steel and strapped supports in descending heights.
Row 15 contains broken roof edges in four rotations. Place over exposed floors.
Row 16 contains boards, reinforcement, masonry and red contamination overlays.

ArchitectureIndex.csv lists the sprite names and coordinates. Export the visible Aseprite layers together without trimming and retain the Unity .meta file to preserve references.
