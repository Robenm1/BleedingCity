local function rgb(h,a) return app.pixelColor.rgba(tonumber(h:sub(1,2),16),tonumber(h:sub(3,4),16),tonumber(h:sub(5),16),a or 255) end
local function pal(t) local p={} for h in t:gmatch("%x+") do table.insert(p,rgb(h)) end return p end
local coats={"493a32 84604b bc8965","293f4c 476779 7794a1","40373d 775053 ac7465","48483a 78785a a6a383","343644 585d73 90939f","404745 667774 9baa99","564531 997448 d3a95f","353e49 536578 8297a4"}
for i=1,8 do
local s=Sprite(36,24,ColorMode.RGB)
local im=Image(36,24,ColorMode.RGB)
local function layer(name)
 local l=s:newLayer() l.name=name s:newCel(l,1,im) im=Image(36,24,ColorMode.RGB)
end
local function dot(x,y,c,r)
 r=r or 0
 for a=-r,r do for b=-r,r do if a*a+b*b<=r*r+0.3*r and x+a>=0 and x+a<36 and y+b>=0 and y+b<24 then im:drawPixel(x+a,y+b,c) end end end
end
local function line(x,y,u,v,c,r)
 local n=math.max(1,math.abs(x-u),math.abs(y-v))
 for k=0,n do dot(math.floor(x+.5+(u-x)*k/n),math.floor(y+.5+(v-y)*k/n),c,r) end
end
local j=pal(coats[i])
local p=pal("191e25 29303a 414855 606874 342824 644c3c 936354 c49577 d9b398 968574 d4bd92")
local ink=p[1]
local skin=i%3==0 and p[7] or p[8]
local a=({3,6,2,7,3,5,2,6})[i]
local b=({20,17,21,19,16,20,18,21})[i]
local h=({8,13,9,10,14,9,13,11})[i]
local t=({6,9,4,8,7,5,9,5})[i]
local f=({19,15,17,20,16,19,15,17})[i]
local function limbs(pass)
 local function seg(x,y,u,v,c,d)
 if pass then line(x,y+2,u,v+2,rgb("151827",113),3)
 else line(x,y,u,v,ink,2) line(x,y,u,v,c,1) line(x,y-1,u-1,v-1,d) end end
 for _,l in ipairs({{10,12,12,5,a,i%2==0 and 6 or 16},{11,14,9,18,b,i%3==0 and 16 or 4}}) do
 local x,y,e,q,z,w=table.unpack(l)
 seg(x,y,e,q,j[1],j[2]) seg(e,q,w,z,j[2],j[3])
 if not pass then dot(w,z,ink,1) dot(w,z,skin) dot(w+1,z,p[7]) end
 end
 for _,l in ipairs({{11,t,32},{14,f,i%2==0 and 29 or 32}}) do
 local y,z,w=table.unpack(l) local m=math.floor((z+y)/2)+(i%2==0 and -2 or 1)
 seg(18,y,25,m,p[2],p[3]) seg(25,m,w-2,z,p[3],p[4])
 if not pass then line(w-2,z,w+1,z+(y==11 and -1 or 1),ink,1) line(w-2,z-1,w,z-1,p[6]) dot(25,m,p[4]) end
 end
end
limbs(true) line(5,13,19,14,rgb("171a24",150),4)
for k=1,12 do dot(5+(k*i+2)%8,11+(k*7+i)%6,rgb("63202a",170),k%3) end
layer("Contact shadow and stains")
limbs(false) layer("Sleeves trousers and boots")
line(11,12,18,12,ink,4) line(11,12,18,12,j[1],3)
line(11,11,17,11,j[2],2) line(10,9,16,9,j[3])
line(10,12,17,12,j[1]) line(18,9,18,15,ink) dot(18,12,p[10])
line(12,9,15,15,p[2]) line(13,9,16,15,p[6])
line(14,10,16,10,j[3]) dot(15,11,p[11]) dot(12,14,j[2])
if i%2==0 then line(11,10,14,10,p[3],1) line(11,9,14,9,p[4]) end
dot(6,h,ink,3) dot(5,h,p[5],2) dot(7,h,skin,2)
line(5,h-2,7,h-2,p[6]) dot(6,h,p[5]) dot(8,h,p[5]) dot(7,h+1,p[7])
if i%3==1 then line(4,h-1,8,h-1,p[2],1) line(4,h-2,7,h-2,p[4]) end
layer("Coat belt straps and head")
s:saveAs("ArtSource/Aftermath/Fallen"..i..".aseprite")
s:saveCopyAs("ArtSource/Aftermath/Fallen"..i..".png")
s:saveCopyAs("Assets/Sprites/TileSet/TheBleedingCity/Aftermath/Fallen"..i..".png")
s:close()
end
