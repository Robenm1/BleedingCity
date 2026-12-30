local dir="ArtSource/DeadShores/"
local dest="Assets/Sprites/TileSet/DeadShores/"
local pc=app.pixelColor
local f,R,sin=math.floor,math.random,math.sin
local function pal(str)
 local p={} for h in str:gmatch("%x+") do p[#p+1]=pc.rgba(tonumber(h:sub(1,2),16),tonumber(h:sub(3,4),16),tonumber(h:sub(5),16),255) end return p
end
local beach=pal("2c202c 3e2530 512c37 62343c 733e45 874d52 965c60 a86a68 473840 5c4749 755754 906963 515355 616567 727778 858a86 93968d a7a99d b8b9aa c8c7b5 d7d3be 383a43 454953 54585c 656865 77776d 897c69 a99579 cab696 92817b b09f91 d4cbbc e7e3d3 747b81 878c8e 9ea5a4")
local old=pal("211622 331923 441d27 56232a 6a2a31 80343a 924349 aa5a55 39272e 503639 694342 865b52 343137 434044 514e4c 625d56 726e68 858179 99958b afa99c c4bba3 24242b 302e34 3d393b 4a4543 605550 846e60 a3846e c5a88a 80605a a4887a c9b6a0 e1d7bc 57515a 69656a 878187")
local lut={} for i,c in ipairs(old) do lut[c]=beach[i] end
for _,entry in ipairs({{"DeadShores",""},{"Harbor","AbandonedHarbor/"},{"Lighthouse","AbandonedHarbor/"},{"Cliffs","CoastalCliffs/"}}) do
 local name=entry[1]
 local s=app.open(dir.."BeforePale/"..name..".aseprite")
 local cache={}
 for _,cel in ipairs(s.cels) do
 local im=cel.image:clone()
 for it in im:pixels() do
 local c=it()
 if pc.rgbaA(c)>0 then
 if not cache[c] then
 local r,g,b=pc.rgbaR(c),pc.rgbaG(c),pc.rgbaB(c)
 local t=name=="Cliffs" and .29 or .21
 if r>g*1.35 then t=.16 end
 if g<34 then t=t*.48 end
 cache[c]=name=="DeadShores" and lut[c] or pc.rgba(f(r*(1-t)+198*t),f(g*(1-t)+211*t),f(b*(1-t)+211*t),255)
 end
 it(cache[c])
 end end
 cel.image=im
 end
 s:saveAs(dir..name..".aseprite") s:saveCopyAs(dir..name..".png") s:saveCopyAs(dest..entry[2]..name..".png") s:close()
end
local function read(path)
 local t=app.open(path)
 local im=Image(t.width,t.height,ColorMode.RGB)
 im:drawSprite(t,1)
 t:close()
 return im
end
local city=read("Assets/Sprites/TileSet/TheBleedingCity/CapitalGround/CapitalGround.png")
local sand=read(dir.."DeadShores.png")
local s=Sprite(1024,256,ColorMode.RGB)
local a,b=Image(1024,256,ColorMode.RGB),Image(1024,256,ColorMode.RGB)
local D=pal("394446 536062 737e7b 99a097 bcc2b0 d7d2ba 535f50 727f5d 94a06f b7b983 dad2a3 815b44 af7953")
math.randomseed(223)
for n=0,63 do
local row,m=f(n/16),n%16
local X,Y=m*64,row*64
local function bit(k) return f(m/2^k)%2 end
local function dot(x,y,c) b:drawPixel(X+x,Y+y,D[c]) end
local function line(x,y,u,v,c)
 local l=math.max(1,math.abs(x-u),math.abs(y-v))
 for k=0,l do dot(f(x+.5+(u-x)*k/l),f(y+.5+(v-y)*k/l),c) end
end
if row<3 then
 local src=(row==0 and 8 or row==1 and 0 or 0)+m%5
 for y=0,31 do
 local h=math.abs(2*y-31)
 for x=h,63-h do
 local u=(y+.5)/32+(x-31.5)/64 local v=(y+.5)/32-(x-31.5)/64
 local edge=math.min(u,v,1-u,1-v)
 local w=(1-u)*(1-v)*bit(0)+u*(1-v)*bit(1)+u*v*bit(2)+(1-u)*v*bit(3)
 local d=w+edge*(.23*sin(x*.45+y*.52+n)+.13*sin(y*1.4-x*.17)+R()*.17-.08)
 local worn=sin(x*.18+y*.24+n)+sin(x*.39-y*.36)+sin(y*1.1+x*.41)
 if row==2 then d=d-.19*(worn+1.5)-.10*R() elseif m>0 and m<15 then d=d+.093*worn+.1*(R()-.5) end
 local c=sand:getPixel((2+n%4)*64+x,96+y)
 local stone=city:getPixel(src%16*64+x,f(src/16)*64+32+y)
 if d>.5 and pc.rgbaA(stone)>0 then c=stone end
 if row==2 and d>.5 and R(6)==1 then c=D[4] end
 if math.abs(d-.5)<.055 then c=d>.5 and D[2] or D[5] end
 if math.abs(d-.5)<.18 and R(8)==1 then c=D[R(2,6)] end
 a:drawPixel(X+x,Y+y+32,c)
 end end
else
 for j=1,7 do
 local x,y=R(14,48),R(42,53)
 local l=R(1,5)
 line(x,y,x+l,y,2) line(x,y-1,x+l-1,y-1,R(3,5)) dot(x,y-2,6)
 end
 for j=1,2+m%3 do
 local x,y=R(17,45),R(42,52)
 for i=1,11 do local u=x+R(-6,6) local v=y-R(2,10)
 line(x,y,u,v,7+i%3) dot(u,v,R(9,11)) end
 end
 if m>=8 then
 local x,y=29,49
 for j=0,4 do line(x,y+j,x+16,y-8+j,5-j%4) end
 line(x+3,y,x+1,y-8,12) line(x+10,y-4,x+9,y-12,13)
 if m>=12 then line(x+1,y-8,x+9,y-12,12) end
 end
end end
s.layers[1].name="Pavement under windblown sand" s:newCel(s.layers[1],1,a)
local l=s:newLayer() l.name="Shingle dune grass and rebar" s:newCel(l,1,b)
s:saveAs(dir.."SaltRoad.aseprite") s:saveCopyAs(dir.."SaltRoad.png") s:close()
print("Done")
