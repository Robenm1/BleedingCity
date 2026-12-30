local W,H=1024,512
local s=Sprite(W,H,ColorMode.RGB)
local P={}
for h in ("11151c 1a2028 222933 2d3640 38434d 46535d 56636b 65737a 79878a 8e9997 a6aca2 241f24 392f32 503639 6e4141 915652 10121b 222131 504c50 7f7973 b6b4a1"):gmatch("%x+") do P[#P+1]=app.pixelColor.rgba(tonumber(h:sub(1,2),16),tonumber(h:sub(3,4),16),tonumber(h:sub(5),16),255) end
local F,T,D=Image(W,H,ColorMode.RGB),Image(W,H,ColorMode.RGB),Image(W,H,ColorMode.RGB)
local sin,abs,f,min,max=math.sin,math.abs,math.floor,math.min,math.max
local function hash(x,y) return (sin(x*343.3+y*76.17)*24617)%1 end
for n=0,127 do
local r,m=f(n/16),n%16
local ox,oy=m*64,r*64
local function px(I,x,y,c)
 if x>=0 and x<64 and y>=0 and y<64 then I:drawPixel(ox+x,oy+y,P[c]) end
end
local function bit(b) return f(m/2^b)%2==1 end
local function surface(x,y,u,v)
 local X=x+sin(y*.47+n)*1.8+sin(y*2)*.7
 local Y=y+sin(x*.27+n)*.85
 local a,b=1e5,1e5
 local key=0
 for i=f(X/15)-1,f(X/15)+1 do for j=f(Y/7)-1,f(Y/7)+1 do
 local dx=X-(i+hash(i+n,j)*.8)*15
 local dy=Y-(j+hash(i,j+n)*.85)*7
 local dist=abs(dx)+abs(dy)*1.65+.35*abs(dx+dy)
 if dist<a then b=a a=dist key=hash(i+73,j+n) elseif dist<b then b=dist end
 end end
 local c=6+f(key*3)
 if b-a<.93 then c=4 elseif b-a<2.1 then c=9 end
 local p=hash(x,y+n)
 if p>.967 then c=c+1 elseif p<.034 then c=c-1 end
 if r==0 and m>=4 and m<8 then
 local z=y-16+sin(x*.38+n)*2+sin(x*.78)*.9
 if abs(z)<1.5 then c=2 elseif abs(z)<2.6 then c=10 end
 elseif r==0 and m>=8 and m<12 then
 if key<.38 then c=p>.87 and 6 or (b-a<2 and 17 or 18) end
 elseif r==0 and m>=12 then
 local w=sin(x*.21+n)+sin(y*.65)+sin(y*.33+x*.17)
 if w>1 then c=w>1.3 and 13 or 14 if p>.85 then c=16 end end
 elseif r==5 then
 local dist=math.sqrt((u-.5)^2+(v-.5)^2)
 if bit(0) and u<.5 or bit(2) and u>.5 then dist=min(dist,abs(v-.5)) end
 if bit(1) and v<.5 or bit(3) and v>.5 then dist=min(dist,abs(u-.5)) end
 if dist<.20+.022*sin(x*.93+y) then c=c-2 if p>.9 then c=9 end
 elseif dist<.25 then c=p>.5 and 4 or 7 end
 end
 return c
end
local function wall(x,y,h)
 local lean=x+f(1.8*sin(y*.26+n)+y*.12+sin(y*1.6)*.47)
 local j=f(lean/9)
 local q=(lean+f(hash(j,n)*3))%9
 local layer=f((y+sin(.22*x+n)*1.5)/7)
 local c=3+f(hash(j+layer,n)*2)+(x<32 and 1 or 0)
 if q==0 then c=2 elseif q==1 or q==2 then c=c+1 elseif q>6 then c=c-1 end
 if (y+f(sin(.22*x+n)*1.5))%7==0 and hash(j,layer)>.45 then c=c-2 end
 if y<3 then c=c+1 elseif y>h-5 then c=c-1 end
 if y>=h-3 and sin(x*.23+n)>.3 then c=hash(x,n)>.78 and 15 or 13 end
 if hash(x,y+n)>.966 then c=c+1 end
 return max(1,c)
end
for x=0,63 do
 local a=f(abs(x-31.5)/2)
 local lo,hi=a,31-a
 local high=32
 local exposed=false
 if r>=1 and r<=4 then
 high=r==3 and 16 or 32
 local function inset(y)
 local u,v=(y+.5)/32+(x-31.5)/64,(y+.5)/32-(x-31.5)/64
 local d=1
 if bit(0) then d=min(d,u) end
 if bit(1) then d=min(d,v) end
 if bit(2) then d=min(d,1-u) end
 if bit(3) then d=min(d,1-v) end
 local z=.18*sin(x*.63+n)+.13*sin(x*1.85)+.26*sin(x*.31+n)
 local amt=r==2 and .102 or r==4 and .134 or .044
 if r==2 then amt=amt+.09*(abs(u-.5)+abs(v-.5))^4 end
 return d<amt*(1+z)*min(1,(32-abs(x-31.5))/7)
 end
 while lo<=hi and inset(lo) do lo=lo+1 end
 while hi>=lo and inset(hi) do hi=hi-1 end
 exposed=hi<31-a
 elseif r==0 or r==5 then high=0
 elseif r==7 then exposed=m>=8 or ((x<32)==(m%2==0)) end
 if lo<=hi then
 if exposed then for j=1,high do px(F,x,32+hi-high+j,wall(x,j,high)) end end
 local last=100
 for y=hi,lo,-1 do
 local u,v=(y+.5)/32+(x-31.5)/64,(y+.5)/32-(x-31.5)/64
 local c=surface(x,y,u,v)
 if r==6 then
 local z=m%2==0 and 1-u or 1-v
 local height=m>=8 and 16 or 32
 local steps=m%8>=4 and height or (m%4<2 and 8 or 5)
 high=f(f(z*steps)*height/(steps-1))
 if m%8>=6 then high=max(0,min(height,high+f(sin(x*.35+n)*1.3))) end
 if m%8<4 and (z*steps)%1<.27 then c=10 end
 end
 local Y=32+y-high
 if r==6 then for j=Y+1,min(last-1,32+y) do px(F,x,j,wall(x,j-Y,y==hi and high or 32)) end end
 if exposed and y==hi then c=10 elseif exposed and y==hi-1 then c=8 end
 px(T,x,Y,c)
 last=Y
 end
 end
end
if r==7 then
 local left=m%2==0
 local center=left and 16 or 47
 local radius=10+m%4
 for dx=-radius-3,radius+3 do
 local x=center+dx
 local base=63-f(abs(x-31.5)/2)
 local roof=f((19+m%3*3)*math.sqrt(max(0,1-(dx/(radius+1))^2))+sin(dx*1.6+m)*1.2)
 for j=0,roof+3 do
 local c=1
 if j>roof or abs(dx)>radius then c=j>=roof+3 and 7 or 3
 elseif abs(dx)>radius-2 or j>roof-2 then c=2
 elseif j<3 then c=m>=8 and 14 or 4
 elseif m>=4 and m<8 and j>=roof-abs(f(4*sin(dx*2))) then c=3
 elseif m>=12 and dx%5==0 then c=5 end
 px(D,x,base-j,c)
 end
 end
end
if r==4 or r==7 then
 for i=1,12 do
 local x=5+f(hash(i,n)*54)
 local y=62-f(abs(x-31.5)/2)-f(hash(n,i)*4)
 local w=2+f(hash(i,n+5)*4)
 if r==7 and (m>=8 or ((x<32)==(m%2==0))) or r==4 and ((x<32 and bit(3)) or (x>=32 and bit(2))) then
 for j=-w,w do for k=0,f((w-abs(j))*.76) do
 px(D,x+j,y-k,k==0 and 2 or (k==f((w-abs(j))*.76) and 8 or j<0 and 6 or 4))
 end end end
 end
end
end
s.layers[1].name="Sea scarps"
s:newCel(s.layers[1],1,F)
for _,pair in ipairs({{"Weathered crowns",T},{"Caves and scree",D}}) do local l=s:newLayer() l.name=pair[1] s:newCel(l,1,pair[2]) end
local path="ArtSource/DeadShores/Cliffs"
s:saveAs(path..".aseprite")
s:saveCopyAs(path..".png")
s:close()
local test=Sprite(512,320,ColorMode.RGB)
local out=Image(512,320,ColorMode.RGB)
local function place(n,x,y)
 for _,src in ipairs({F,T,D}) do out:drawImage(Image(src,Rectangle(n%16*64,f(n/16)*64,64,64)),Point(x,y)) end
end
for j=0,8 do for i=0,8 do
local X,Y=224+(i-j)*32,(i+j)*16
place((i+j)%4,X,Y)
end end
for j=1,6 do for i=1,6 do
local X,Y=224+(i-j)*32,(i+j)*16
local mask=(i==1 and 1 or 0)+(j==1 and 2 or 0)+(i==6 and 4 or 0)+(j==6 and 8 or 0)
place(i==6 and j==3 and 113 or 16+mask,X,Y)
end end
place(97,96,144)

test:newCel(test.layers[1],1,out)
test:saveCopyAs("ArtSource/DeadShores/JoinTest.png")
test:close()
