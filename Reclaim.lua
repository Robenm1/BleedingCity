math.randomseed(716)
local R=math.random
local pc=app.pixelColor
local function col(h) return pc.rgba(tonumber(h:sub(1,2),16),tonumber(h:sub(3,4),16),tonumber(h:sub(5),16),255) end
local function colors(s) local t={} for a in s:gmatch("%x+") do table.insert(t,col(a)) end return t end
local rock=colors("24343f 354854 465965 566c77 687d85 7b8e93 91a1a1 a2adab b1b7ae c1c4b8 d1d0be dedaca e9e4ce")
local leaf=colors("223c37 314d40 405f49 527251 68865a 809761 9baa70 b6bd83 d1d29a")
local rust=colors("333c40 4d5150 64635a 797267 928273 ac9780 c3ae91 d9c59f e7d2a3")
local scar=colors("1b202b 2d2b37 45343e 62424a 82515a 9b535a b9585c d06562 dc8b78 f0b593")
local function clamp(i,n) return math.max(1,math.min(n,math.floor(i))) end
local function P(img,x,y,c)
 if x>=0 and x<img.width and y>=0 and y<img.height then img:drawPixel(math.floor(x),math.floor(y),c) end end
local function line(img,x,y,a,b,c)
 local n=math.max(1,math.abs(x-a),math.abs(y-b))
 for j=0,n do P(img,x+(a-x)*j/n,y+(b-y)*j/n,c) end end
local function tuft(im,x,y,s)
 for i=1,14 do local a=x+R(-s,s) local h=R(2,s+1)
 line(im,a,y,a+R(-2,3),y-h,leaf[R(2,6)])
 P(im,a+1,y-h,leaf[R(6,9)]) end end
local function convert(set,n,kind)
 local base="ArtSource/"..set.."/"..n
 local active="Assets/Sprites/TileSet/TheBleedingCity/"..set.."/"..n..".png"
 local src=base..".aseprite"
 if not app.fs.isFile(src) then src=active end
 local spr=app.open(src)
 for _,cel in ipairs(spr.cels) do
 local im=cel.image:clone()
 local function solid(x,y) return x>=0 and y>=0 and x<im.width and y<im.height and pc.rgbaA(im:getPixel(x,y))>0 end
 for it in im:pixels() do
 local v=it()
 if pc.rgbaA(v)>0 then
 local x,y=it.x,it.y
 local r,g,b=pc.rgbaR(v),pc.rgbaG(v),pc.rgbaB(v)
 local l=(g*2+b+r)/4
 local a=rock
 local k=l/14-0.1
 if kind=="street" or kind=="yard" then k=k+1.4 end
 if kind=="building" then k=k+.55 end
 if r>b*1.12 then a=rust k=l/18+1 end
 if kind=="rift" and r>g*1.48 then a=scar k=r/25 end
 if kind=="rift" and b>g*1.22 and r>g*.8 then a=rock k=l/13 end
 if l<28 then k=l/17 end
 if R(15)==1 and l>40 then k=k+R(-1,1) end
 it(a[clamp(k,#a)])
 end end
 if kind=="building" then
 for x=1,im.width-2 do
 local limit=math.floor(im.height/2)
 for y=0,limit do
 if solid(x,y) and solid(x,y+3) then
 if R(6)==1 then
 local u=x
 for j=0,R(5,math.min(65,im.height-1)) do
 if R(5)==1 then u=u+R(-1,1) end
 if solid(u,y+j) then
 P(im,u,y+j,leaf[2])
 for q=1,3 do local dx=u+R(-2,2)
 if solid(dx,y+j) then P(im,dx,y+j,leaf[R(2,7)]) end end end end end
 break end end end
 elseif kind=="street" or kind=="yard" or kind=="rift" then
 local cell=n:find("32") and 32 or 64
 for i=1,math.floor(im.width*im.height/100) do
 local x,y=R(4,im.width-5),R(4,im.height-5)
 if solid(x,y) and x%cell>6 and x%cell<cell-6 and y%cell>6 and y%cell<cell-6 and solid(x+4,y) and solid(x,y+3) then
 if R(7)==1 then
 for j=1,10 do local a,b=x+R(-4,4),y+R(-2,2)
 if solid(a,b) then P(im,a,b,leaf[R(3,6)]) end end end end end
 end
 cel.image=im
 end
 spr:saveAs(base..".aseprite")
 if app.fs.isFile(active) then spr:saveCopyAs(active) else spr:saveCopyAs(base..".png") end
 spr:close()
end
for _,n in ipairs({"CapitalGround","CapitalArchitecture","IndustrialDistrict","RuptureZone"}) do convert(n,n,n=="CapitalGround" and "street" or n=="CapitalArchitecture" and "facade" or n=="IndustrialDistrict" and "yard" or "rift") end
convert("IndustrialDistrict","Industrial32","yard")
convert("RuptureZone","Rupture32","rift")
for _,n in ipairs({"Arcade","Bunker","Shell","Tenement","Stacks","Wreck","Lamp","Viaduct","Fence","Carriage","Underpass","Spall"}) do convert("Aftermath",n,(n=="Arcade" or n=="Bunker" or n=="Shell" or n=="Tenement") and "building" or "prop") end
for _,n in ipairs({"BrickRow","ExchangeHouse","FoundryCourt"}) do convert("CapitalArchitecture",n,"building") end
local function oval(im,x,y,w,h,c)
 for j=-h,h do local a=math.floor(w*math.sqrt(1-(j/h)^2)) line(im,x-a,y+j,x+a,y+j,c) end end
for i=1,16 do
 local s=Sprite(96,112) local im=Image(96,112)
 local function bush(x,y,w,h)
 for j=1,48 do local a,b=R(-w,w),R(-h,h)
 if (a/w)^2+(b/h)^2<1 then
 local k=clamp(4-b/h*2-a/w+R(-1,1),7)
 oval(im,x+a,y+b,R(4,8),R(3,6),leaf[clamp(k-1,8)])
 for z=1,27 do local u,v=x+a+R(-6,5),y+b+R(-6,1)
 line(im,u,v,u+R(0,2),v,leaf[clamp(k+R(-1,2),9)]) end end end end
 if i<=5 then
 oval(im,49,102,25,7,pc.rgba(31,53,52,115))
 for a=-4,4 do line(im,48+a,102,45+a,42,rust[a<0 and 3 or 1]) end
 for j=1,12 do local x,y=R(18,77),R(18,64)
 line(im,46,83,x,y,rock[1]) line(im,46,82,x-1,y,rock[2])
 bush(x,y,13,10) end
 bush(46,27,24,16)
 elseif i<9 then bush(48,92,29,10)
 elseif i<=14 then
 for j=1,65 do local x,y=R(-40,40),R(-14,14)
 if math.abs(x)+math.abs(y)*2<43 then tuft(im,48+x,93+y,R(3,7)) end end
 else
 for j=1,15 do local x,y=R(26,69),R(88,99)
 oval(im,x,y,16,5,rock[4]);oval(im,x,y,14,4,col("839da5"))
 line(im,x-7,y-1,x+6,y-1,col("a9bfc4")) end
 end
 s:newCel(s.layers[1],1,im)
 s:saveAs("ArtSource/Reclaimed/Green"..i..".aseprite")
 s:saveCopyAs("Assets/Sprites/TileSet/TheBleedingCity/Reclaimed/Green"..i..".png") s:close()
end
