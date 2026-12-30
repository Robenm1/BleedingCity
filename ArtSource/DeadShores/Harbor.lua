local W,H=1024,512
local s=Sprite(W,H,ColorMode.RGB)
local P={}
for h in ("11171f 1b242c 27323b 36434a 48585d 647479 899697 b2b7ad 292327 3b3030 514039 6b5142 84684f 9f805d c4a47b 39272b 58322f 7b4032 9a5136 b66c41 505458 646968 787c78 91938a afad9b cdc5ab 562532 80383c 9a4540 353e3e 56625a 838974"):gmatch("%x+") do P[#P+1]=app.pixelColor.rgba(tonumber(h:sub(1,2),16),tonumber(h:sub(3,4),16),tonumber(h:sub(5),16),255) end
local A,B,C=Image(W,H,ColorMode.RGB),Image(W,H,ColorMode.RGB),Image(W,H,ColorMode.RGB)
local f,abs,min,max,sin=math.floor,math.abs,math.min,math.max,math.sin
local ox,oy,I
local function p(x,y,c)
 x=f(x+.5) y=f(y+.5)
 if x>=0 and x<64 and y>=0 and y<I.height-oy and y<(I.height==160 and 160 or 64) then I:drawPixel(ox+x,oy+y,P[c]) end
end
local function L(x,y,u,v,c)
 local n=max(1,abs(u-x),abs(v-y))
 for k=0,n do p(x+(u-x)*k/n,y+(v-y)*k/n,c) end
end
local function rect(x,y,w,h,c) for j=0,h-1 do L(x,y+j,x+w-1,y+j,c) end end
local function oval(x,y,w,h,c)
 for j=-h,h do local a=f(w*math.sqrt(1-(j/h)^2)) L(x-a,y+j,x+a,y+j,c) end
end
local function post(x,y,h)
 rect(x-3,y-h,7,h,1) rect(x-2,y-h,4,h-1,10) rect(x-2,y-h,1,h-2,13)
 oval(x,y-h,3,1,14) L(x-1,y-h,x+1,y-h,11)
 for k=3,5,2 do L(x-3,y-h+k,x+2,y-h+k,14) end
 L(x-2,y-2,x+1,y-2,27)
end
local function rope(x,y,u,v)
 for i=0,abs(u-x) do local t=i/abs(u-x) local a=x+(u-x)*t local b=y+(v-y)*t+sin(3.14159*t)*4
 p(a,b+1,9) p(a,b,i%4==0 and 12 or 15) end
end
local function box(x,y,w,h,d,metal)
 for j=0,w+d-1 do
 local left=j<w local z=y-f(abs(j-w)/2)
 local c=metal and (left and 18 or 16) or (left and 12 or 10)
 L(x+j,z-h,x+j,z,1)
 L(x+j,z-h+1,x+j,z-1,j%4==0 and c-1 or c)
 if j%4==1 then L(x+j,z-h+1,x+j,z-2,c+1) end
 local top=y-h-f((w+d)/2)+f(abs(j-d)/2)
 L(x+j,top,x+j,z-h,metal and (j%4==0 and 19 or 17) or (j%5==1 and 12 or 14))
 p(x+j,z-h,metal and 20 or 15)
 end
 L(x+w,y-h,x+w,y,2)
 if not metal then L(x+1,y-f(w/2)-1,x+w-1,y-h+1,14) L(x+1,y-f(w/2)-h+1,x+w-1,y-1,14) end
end
local R=math.random
for n=0,127 do
local r,m=f(n/16),n%16
math.randomseed(837+n*131)
ox,oy=m*64,r*64 I=A
local function bit(k) return f(m/2^k)%2==1 end
if r<=5 then
for y=0,31 do
 local a=abs(2*y-31)
 for x=a,63-a do
 local u=f((2*y+x-30.5)/2) local v=f((2*y-x+32.5)/2)
 local wood=11+(f(u/4)*7+f((v+f(u/4)*11)/23))%3
 if u%4==0 then wood=9 elseif u%4==1 then wood=wood+1 end
 if (v+f(u/4)*11)%23==0 then wood=10 end
 if R(25)==1 then wood=wood-1 end
 if u%4==2 and v%14==2 then wood=3 end
 local rock=22+(f(u/16)+f(v/16))%2
 if u%16==0 or v%16==0 then rock=4 elseif u%16==1 or v%16==1 then rock=24 end
 if R(16)==1 then rock=rock+1 end
 if sin(x*.37)+sin(y*.88)+sin(u*.22)>2.25 then rock=21 end
 local iron=(u%3==0 or v%3==0) and 4 or 2
 if u%8<=1 or v%16<=1 then iron=(u%8==0 or v%16==0) and 6 or 3 end
 if sin(x*.34)+sin(y*.6+n)+sin(v*.53)>1.65 then iron=iron%3+17 end
 local c=wood local show=true
 if r<=2 then
 c=({wood,rock,iron})[r+1]
 for k,d in ipairs({u,v,31-u,31-v}) do
 if bit(k-1) and d<3 then
 c=({{10,14,9},{24,25,21},{17,20,3}})[r+1][d+1]
 if d==1 and (u+v)%6==1 then c=2 end
 if d==0 and k>=3 then
 for j=1,7 do
 local side=r==1 and (k==3 and 4 or 21) or (r==0 and 10 or 3)
 if (u+v)%8<1 then side=2 end
 if j>5 then side=(u+v)%7<3 and 27 or 2 end
 if y+24+j<64 then p(x,y+24+j,side) end end end
 end end
 elseif r==3 then
 local z=(bit(0) and (32-u)*(32-v) or 0)+(bit(1) and u*(32-v) or 0)+(bit(2) and u*v or 0)+(bit(3) and (32-u)*v or 0)
 c=z>512 and rock or wood
 if abs(z-512)<41 then c=z>512 and 24 or 3 end
 else
 local dist=max(abs(u-15.5),abs(v-15.5))
 if bit(0) and u<16 or bit(2) and u>=16 then dist=min(dist,abs(v-15.5)) end
 if bit(1) and v<16 or bit(3) and v>=16 then dist=min(dist,abs(u-15.5)) end
 show=dist<9
 if dist==8.5 then c=10 elseif dist==7.5 then c=14 end
 if r==5 then
 if u%9==3 and v>12 or v%11==4 and u<15 or (u+f(v/4)*3+m)%17<2 and v>14 then show=false end
 if (u-14)^2+(v-18)^2<15+sin(u*2)*8 then show=false end
 if m>=8 and c==14 then c=18 end
 end
 if show then for j=1,3 do p(x,y+24+j,j==3 and 1 or 10) end end
 end
 if show then p(x,y+24,c) end
 end
end
I=B
if r==4 or r==5 then
 for j,q in ipairs({{16,40},{32,32},{47,40},{32,48}}) do
 if r==4 or j%2==1 then post(q[1],q[2]+3,r==4 and 11 or 6) end end
 if r==4 and not bit(0) then rope(16,35,32,27) end
 if r==4 and not bit(2) then rope(32,43,47,35) end
end
elseif r==6 then
I=B
if m<4 then box(7,56,32,17,18,true)
 for j=0,1 do local x=43+j*7 local y=53-j*4 L(x,y,x,y-14,6) p(x,y-8,25) end
 if m%2==1 then box(22,61,13,10,12,false) end
 if m==3 then rect(17,30,8,7,2) end
 if m>=2 then L(11,30,35,42,21) L(12,30,36,42,21) end
elseif m<8 then
 box(6,56,28,22,22,false)
 for x=0,27 do local y=55-f((28-x)/2)
 if x>7 and x<18 then L(6+x,y-16,6+x,y,1)
 elseif x>18 and x<26 then L(6+x,y-17,6+x,y-10,x==22 and 10 or 2) end end
 for j=-14,14 do
 local x=18+j local y=5+abs(j)
 for k=0,30 do local z=f(k/2)
 if not(m>=6 and j>4 and k>12 and k<22) then p(x+k,y+z,j%4==0 and 3 or (m%2==1 and (j<0 and 18 or 16) or (j<0 and 6 or 4))) end end end
 L(18,5,48,20,19)
elseif m<12 then
 for j=0,1 do local x=15+j*21
 post(x,52+j*5,33) L(x-2,48,x+2,22,18) end
 for j=0,4 do L(9,12+j,54,24+j,j==0 and 20 or 17) end
 L(16,42,35,23,19) L(35,47,16,17,17)
 L(49,26,49,39+m%3*3,2) L(49,39+m%3*3,46,37+m%3*3,5)
 if m>=10 then L(12,16,33,4,4) L(33,4,54,24,3) L(32,3,33,21,17) end
 if m%2==1 then box(8,59,16,13,14,false) end
else
 for j=0,2 do post(10+20*j,40+6*j,19) end
 rope(10,25,30,31) rope(30,31,50,37)
 if m%2==0 then box(13,58,14,11,14,false) end
 if m>=14 then post(24,56,10) end
end
else
I=C
if m<3 then box(15,55,18,14,15,false) if m>0 then box(31,59,13,10,12,m==2) end
elseif m<6 then
 for j=0,3 do local x=12+j*4 local y=46+j*3
 for k=0,3 do L(x,y+k,x+26,y+k-13,10+k) end end
 if m>3 then L(20,40,44,54,15) end
 if m==5 then L(26,39,47,51,10) end
elseif m<9 then
 for j=0,3 do oval(29,48-j,12,5,11) oval(29,47-j,11,4,14) oval(29,47-j,7,3,9) end
 rope(34,44,53,52)
 if m==7 then post(30,50,18) elseif m==8 then post(14,48,13) end
elseif m<12 then
 for j=0,m-9 do local x,y=19+12*j,44+4*j
 rect(x-6,y-15,13,16,17) oval(x,y,6,2,16)
 rect(x-4,y-15,3,15,19)
 for k=4,12,8 do oval(x,y-k,6,2,3) L(x-5,y-k,x+2,y-k,5) end
 oval(x,y-15,6,2,20) p(x+2,y-15,1) end
end
end
end
local tower=Image(64,160,ColorMode.RGB)
I=tower ox=0 oy=0
local function band(y,w,h,a,b,c)
 for j=0,h-1 do
 for x=-w,w do
 local z=f(math.sqrt(1-(x/w)^2)*w*.36)
 local col=x< -w*.7 and b or x<w*.14 and a or x<w*.61 and b or c
 if j>1 and R(22)==1 then col=max(1,col-1) end
 p(32+x,y+j+z,col)
 end end
end
oval(32,144,28,10,2)
band(137,26,6,6,4,3)
oval(32,137,26,9,21)
for y=44,138 do
 local w=f(11+(y-44)*.107)
 for x=-w,w do
 local z=f(math.sqrt(1-(x/w)^2)*w*.36)
 local q=y+z
 local shade=x<-.78*w and 2 or x<.02*w and 0 or x<.35*w and 1 or x<.7*w and 3 or 5
 local red=(y>=63 and y<78 or y>=100 and y<111)
 local col=red and 29-min(2,shade) or 25-shade
 if shade==5 then col=red and 16 or 4 end
 if (y%6==0 and R(6)<4 or (x+f(y/6)*5)%11==0 and R(5)<3) then col=red and 17 or 21 end
 if R(25)==1 then col=red and 22 or 24 end
 if sin(x*1.6)+sin(x*.82+y*.11)+sin(x*.36+y*.3)>1.95 then col=red and 16 or 21 end
 if y>131 then col=shade>2 and 3 or 5 end
 p(32+x,q,col)
 end
end
for _,v in ipairs({{65,13},{101,17},{134,21}}) do band(v[1],v[2],2,21,5,3) end
for _,v in ipairs({{28,55},{37,88},{24,116}}) do
 local x,y=table.unpack(v)
 rect(x-3,y-1,7,12,21) rect(x-2,y,5,10,1) rect(x-1,y+1,1,6,5)
 L(x-4,y+10,x+3,y+10,25)
end
oval(34,128,6,6,3) rect(28,128,13,16,3) oval(34,129,5,5,1) rect(29,129,11,15,1)
for x=29,34 do L(x,128,x,143,x%2==0 and 11 or 10) end
L(28,138,39,132,13) L(29,139,39,133,10)
for j=0,2 do rect(26-j*2,144+j*3,17+j*4,3,4) L(26-j*2,144+j*3,42+j*2,144+j*3,8) end
for y=74,106 do local x=46-f((y-74)*.25)+f(sin(y*.8)*1.3) p(x,y,3) if y%4==0 then p(x-1,y,8) end end
for j=0,5 do L(13+j*7,46,22+j*4,55,3) end
band(42,21,5,18,17,2) oval(32,42,21,7,5)
for x=12,52,5 do L(x,42,x,33,2) end
L(12,33,52,33,17)
band(33,12,10,6,4,2)
rect(21,17,23,19,1)
for j=0,3 do
 local x=22+j*6
 rect(x,18,4,15,3)
 if j~=2 then L(x,23,x+3,19,6) L(x,25,x+3,21,5) end
 L(x-1,17,x-1,35,18)
end
rect(30,26,5,6,12) L(29,32,36,32,20)
L(37,23,42,28,1) L(40,26,37,32,1)
band(34,13,2,20,18,3)
for j=0,11 do L(31-j,6+j,33+j,6+j,17) L(31-j,6+j,31-f(j*.32),6+j,19) end
rect(17,17,31,2,2) L(32,1,32,7,3) L(32,2,38,3,27)
for x=12,52,5 do
 local y=42+f(7*math.sqrt(1-((x-32)/21)^2))
 if x~=42 then L(x,y,x,y-9,2) end
 if x<37 or x>=47 then L(x,y-9,x+5,y-9+(x<22 and 2 or x>37 and -2 or 0),17) end
 p(x,y-9,20)
end
for j=0,3 do
 local crop=Image(tower,Rectangle(0,96-32*j,64,64))
 for y=0,63 do for x=0,63 do
 if j==0 or y<32 then C:drawPixel((12+j)*64+x,448+y,crop:getPixel(x,y)) end
 end end
end
s.layers[1].name="Piers aprons and tide walls"
s:newCel(s.layers[1],1,A)
for _,pair in ipairs({{"Pilings and waterfront",B},{"Cargo and lighthouse",C}}) do local l=s:newLayer() l.name=pair[1] s:newCel(l,1,pair[2]) end
local path="ArtSource/DeadShores/"
s:saveAs(path.."Harbor.aseprite") s:saveCopyAs(path.."Harbor.png") s:close()
local t=Sprite(64,160,ColorMode.RGB)
t:newCel(t.layers[1],1,tower)
t:saveAs(path.."Lighthouse.aseprite") t:saveCopyAs(path.."Lighthouse.png") t:close()
