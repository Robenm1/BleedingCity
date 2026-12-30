local W,H=1024,512
local s=Sprite(W,H,ColorMode.RGB)
local function pal(str)
 local p={} for h in str:gmatch("%x+") do p[#p+1]=app.pixelColor.rgba(tonumber(h:sub(1,2),16),tonumber(h:sub(3,4),16),tonumber(h:sub(5),16),255) end return p
end
local P=pal("211622 331923 441d27 56232a 6a2a31 80343a 924349 aa5a55 39272e 503639 694342 865b52 343137 434044 514e4c 625d56 726e68 858179 99958b afa99c c4bba3 24242b 302e34 3d393b 4a4543 605550 846e60 a3846e c5a88a 80605a a4887a c9b6a0 e1d7bc 57515a 69656a 878187")
local A,B,C=Image(W,H,ColorMode.RGB),Image(W,H,ColorMode.RGB),Image(W,H,ColorMode.RGB)
local abs,floor,sin=math.abs,math.floor,math.sin
local ox,oy
local function dot(img,x,y,c)
 if x>=-.25 and x<32 and y>=-16 and y<16 then if img==C then
 for i=0,1 do for j=0,1 do img:drawPixel(ox+2*x+i,oy+2*y+j,P[j==1 and c>23 and c<=33 and (x+y)%3==0 and c-1 or c]) end end
 else img:drawPixel(ox+floor(2*x+.5),oy+floor(2*y+.5),P[c]) end end
end
local function run(img,x,y,w,c) for k=0,w-1 do dot(img,x+k,y,c) end end
local function stone(x,y,k)
 run(C,x-1,y+1,k+2,22) run(C,x-1,y,k+1,23) run(C,x,y-1,k,34) run(C,x,y,k,25) dot(C,x,y-1,36)
end
local function shell(x,y)
 run(C,x-2,y+1,5,14) run(C,x-1,y-1,3,32) run(C,x-2,y,5,28)
 dot(C,x-1,y,33) dot(C,x+1,y,21) dot(C,x,y+1,31) dot(C,x+2,y-1,20)
end
local function log(x,y,dir)
 for j=0,17 do local a,b=x+j,y+dir*floor(j/3)
 run(C,a,b+2,2,22) dot(C,a,b+1,24) dot(C,a,b,27) dot(C,a,b-1,j%7<3 and 29 or 28)
 if j%5==1 then dot(C,a,b,25) end
 if j>5 and j<11 then dot(C,a,b-2,26) dot(C,a,b-3,28) end
 end
 for j=0,5 do dot(C,x+9+j,y+dir*3-j,25) dot(C,x+10+j,y+dir*3-j,28) end
end
for n=0,127 do
 local row,m=floor(n/16),n%16
 ox,oy=m*64,row*64+32
 math.randomseed(937+n*89)
 local R=math.random
 local function bit(i) return floor(m/2^i)%2 end
 local seed=R(30)
 for Y=0,31 do
 local a=abs(2*Y-31)
 for X=a,63-a do
 local x,y=X/2-.25,Y/2-.25
 local u=(x-15.5)/32+(y+.5)/16
 local v=(15.5-x)/32+(y+.5)/16
 local edge=math.max(0,math.min(u,v,1-u,1-v))
 local z=bit(0)*(1-u)*(1-v)+bit(1)*u*(1-v)+bit(2)*u*v+bit(3)*(1-u)*v
 local noise=sin(x*.48+y*1.1+seed)+.6*sin(x*1.35-y*.77)+.6*sin(.27*x-2*y+seed)
 z=z+edge*noise*.19
 if m==0 then z=0 elseif m==15 then z=1 end
 local k=0
 if row<=1 then k=floor(n/6)%5
 elseif row==2 then k=z>.5 and 1 or 0
 elseif row<=4 then k=z>.5 and 2 or 1
 elseif row==5 then k=z>.5 and 3 or 2
 elseif row==6 then k=z>.5 and 4 or 2 end
 local c=({3,6,15,19,23})[k+1]
 if k<2 then
 local w=sin(y*2.7+.23*sin(x*.59)+seed)+.7*sin(x*.42-y*1.28+seed)+.32*noise
 if w<-.78 then c=c-1 elseif w>1.16 then c=c+1 end
 if w< -1.65 then c=c-1 end
 if w>1.68 then c=c+1 end
 else
 if noise>1.25 then c=c+1 elseif noise< -1 then c=c-1 end
 if R(18)==1 then c=c+(R(2)==1 and 1 or -1) end
 end
 if row==2 and abs(z-.5)<.1 then c=5 end
 if row==3 or row==4 then
 if z>.53 and z<.65 then c=z<.59 and 9 or 14
 elseif z>.36 and z<=.53 then c=z<.42 and 11 or 30 end
 if abs(z-.49)<.05 or (z>.32 and z<.48 and R(row==4 and 3 or 6)==1) then
 dot(B,x,y,R(5)==1 and 31 or (z>.47 and 33 or 32))
 elseif row==4 and abs(z-.29)<.036 and R(4)>1 then dot(B,x,y,31) end
 elseif row==5 and abs(z-.5)<.10 then c=z<.5 and 16 or 17
 elseif row==6 and abs(z-.5)<.076 then c=R(2)==1 and 24 or 13 end
 if k<2 and c<=7 and noise>.45 and sin(y*7+x*.39+seed)> .91 then c=c+1 end
 if k>=2 and c>=14 and c<25 and R(58)==1 then c=c+2 end
 if row<7 then dot(A,x,y,c) end
 end end
 if row<2 and n<12 and n%6>=3 then
 for j=1,3 do local x,y=R(8,19),R(5,10) run(B,x,y,R(3,6),n<6 and 6 or 8) dot(B,x-2,y,7) end
 end
 if row==7 or n==16 or n==22 or n>=28 and n<=31 then
 local t=row==7 and floor(m/4) or ({[16]=0,[22]=1,[28]=0,[29]=1,[30]=2,[31]=3})[n]
 if t==0 then for j=1,4+m%4 do stone(R(8,22),R(5,10),R(1,3)) end
 elseif t==1 then shell(R(10,18),7) for j=1,4 do local x,y=R(8,22),R(5,10) dot(C,x,y,21) dot(C,x+1,y,27) end
 elseif t==2 then log(6+m%2, m%2==0 and 5 or 10,m%2==0 and 1 or -1) if m%4>=2 then stone(11,10,3) end
 else
 for j=-2,2 do local w=9-abs(j)*3+R(2) local x=16-w+R(-2,2)
 run(C,x-1,8+j,2*w+2,13) run(C,x,8+j,2*w,j<0 and 9 or 10) run(C,x+1,8+j,R(2,5),j==1 and 31 or 12) end
 run(C,15,8,6,7) run(C,19,9,3,30)
 end end
end
for n=0,111 do local count=0
for y=0,63 do for x=0,63 do
local solid=A:getPixel(n%16*64+x,floor(n/16)*64+y)~=0
assert(solid==(math.abs(2*x-63)+math.abs(4*(y-32)-62)<=63))
if solid then count=count+1 end end end assert(count==1024) end
print("Coverage OK")
s.layers[1].name="Sand sediment and sea"
s:newCel(s.layers[1],1,A)
for _,pair in ipairs({{"Breaking foam",B},{"Beach finds",C}}) do local l=s:newLayer() l.name=pair[1] s:newCel(l,1,pair[2]) end
s:saveAs("ArtSource/DeadShores/DeadShores.aseprite")
s:saveCopyAs("ArtSource/DeadShores/DeadShores.png")
s:close()
