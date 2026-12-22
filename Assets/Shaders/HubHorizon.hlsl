#ifndef HUB_HORIZON_INCLUDED
#define HUB_HORIZON_INCLUDED
float ruinHash(float id)
{
    float x = frac(id*.1031);
    x *= x+33.33;
    return frac(x*(x+x));
}

// Return solid masonry only. The moon can show through stripped floors.
float towerShell(float u, float y, float count, float seed, float scaleY)
{
    float t = frac(u)*count;
    float id = floor(t)+seed;
    float a = ruinHash(id), b = ruinHash(id+47);
    float h = scaleY*(.052+.205*a*a);
    float x = frac(t)-.5-(b-.5)*y*1.65;
    float width = .245+.17*b;
    float column = floor((x+.5)*10);
    float broken = ruinHash(column+id*13);
    float roof = h*(.75+.28*x*sign(a-.5))+.031*broken;
    float core = step(abs(x-(b-.5)*.24),.064);
    roof += core*.044;
    if (abs(x)>width || y>roof) return 0;
    float level = y/(.016*scaleY);
    float exposed = step(.48,ruinHash(floor(level)+id*17)) + step(roof-.049,y);
    float opening = step(.23,frac(level))*step(.23,frac((x+.5)*6));
    if (exposed>0 && opening>.5 && core<.5 && y>.034) return 0;
    return 1;
}

// A snapped elevated line crosses the view toward the lab window.
float brokenSpan(float u, float y)
{
    float x = frac(u-.458+.5)-.5;
    float gap = abs(x);
    if (gap>.095 || gap<.013) return 0;
    float deck = .069 + x*.24 - max(0,.039-gap)*(x<0 ? 1.65 : .64);
    float pier = abs(frac(gap*25+.45)-.5);
    float depth = deck-y;
    if (depth>=0 && depth<.011) return 1;
    if (depth>0 && gap>.025 && pier<.042+.105*saturate(1-depth*94)) return 1;
    if (depth<0 && depth>-.012 && frac(gap*150)<.11) return 1;
    return 0;
}

float2 hubRuins(float u, float y)
{
    float farCity = towerShell(u,y,117,12,.84);
    float nearCity = towerShell(u+.127,y,59,61,1.08);
    float rubble = -.009+.022*ruinHash(floor(frac(u)*190))
                         +.012*ruinHash(floor(frac(u)*830));
    if (y<rubble) nearCity=1;
    return float2(farCity,max(nearCity,brokenSpan(u,y)));
}
#endif
