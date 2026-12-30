# Bleeding City / Capital Ground

16 columns by 16 rows. Each cell is 32 square pixels. Use a one-unit Unity grid with 32 pixels per unit. Drag the sliced sprites into a Tile Palette. Paint surfaces below tracks, road markings and debris. No automatic RuleTile or collision behaviour is included.

Rows counted from the top

1. Asphalt and concrete variants
2. Sidewalk paving and breaches
3-5. Raised sidewalk against asphalt
6-8. Intact asphalt surrounded by collapsed ground
9-11. Flush concrete against asphalt
12. Road markings
13. Tram rails
14. Crosswalks, stripes, drains, reinforcement, barriers and bollards
15. Loose debris, wire and corruption
16. Sinkhole fill, modular barricades, tram signals and track remnants

For each transition group the first 47 cells encode connected neighbours of the foreground material. Add north 1, east 2, south 4 and west 8. Count a diagonal only when both adjoining sides connect. Add northeast 16, southeast 32, southwest 64 and northwest 128. Look up the resulting suffix in Index.csv. The final cell is a damaged solid variant. Paint and rails use only the four side bits. Zero is a standalone mark or buffer stop.

Open CapitalGround.aseprite to edit. Keep layer positions and dimensions intact and export all visible layers as CapitalGround.png into Assets/Art/CapitalGround. Keep its existing .meta to preserve sprite references.
