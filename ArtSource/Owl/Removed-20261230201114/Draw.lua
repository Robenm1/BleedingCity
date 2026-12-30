local dir="ArtSource/Owl/"
local s=Sprite(64,64,ColorMode.RGB)
local pc=app.pixelColor
local P={}
-- ink, coat 2-7, fur 8-11, hair 12-17, skin 18-21, magenta 22-24, ice 25-28, boots 29-31
for h in ("171c30 222b45 303b59 415479 516b99 7090c2 93b4dc 7989ab a3b4cf d8e1ec fffbf1 374561 526180 7284a9 91a7d1 b9cef5 d6e5ff b37663 d59b76 f3c397 ffe0ba 652957 a03670 f3729a 2859ac 5f9aee 8ee6fc edffff 272638 493944 885d51"):gmatch("%x+") do P[#P+1]=pc.rgba(tonumber(h:sub(1,2),16),tonumber(h:sub(3,4),16),tonumber(h:sub(5),16),255) end
local layers={s.layers[1]}
for i,name in ipairs({"Ponytail and far sleeve","Boots and gait","Parka and fur","Casting arm","Face and hair","Glasses and frost"}) do
 if i>1 then layers[i]=s:newLayer() end
 layers[i].name=name
end
local im,X,Y
local function rnd(x) return math.floor(x+.5) end
local function p(x,y,c)
 x=rnd(x)+X y=rnd(y)+Y
 if x>=0 and x<64 and y>=0 and y<64 then im:drawPixel(x,y,P[c]) end
end
local function line(x,y,a,b,c)
 local n=math.max(1,math.abs(x-a),math.abs(y-b))
 for k=0,n do p(x+(a-x)*k/n,y+(b-y)*k/n,c) end
end
local function box(x,y,w,h,c) for j=0,h-1 do line(x,y+j,x+w-1,y+j,c) end end
local function oval(x,y,w,h,c)
 for j=-h,h do local a=math.floor(w*math.sqrt(1-(j/(h+.23))^2)+.18) line(x-a,y+j,x+a,y+j,c) end
end
local function poly(c,t)
 local lo,hi=100,-100
 for k=2,#t,2 do lo=math.min(lo,t[k]) hi=math.max(hi,t[k]) end
 for y=lo,hi do local xs={}
 for k=1,#t,2 do local l=k%#t+2 if l>#t then l=1 end
 local a,b,u,v=t[k],t[k+1],t[l],t[l+1]
 if (b<=y and v>y) or (v<=y and b>y) then xs[#xs+1]=rnd(a+(u-a)*(y-b)/(v-b)) end end
 table.sort(xs) for j=1,#xs-1,2 do line(xs[j],y,xs[j+1],y,c) end end
 for k=1,#t,2 do local l=k+2 if l>#t then l=1 end line(t[k],t[k+1],t[l],t[l+1],c) end
end
local function stroke(x,y,a,b,w,c)
 local n=math.max(1,math.abs(a-x),math.abs(b-y))
 for k=0,n do oval(x+(a-x)*k/n,y+(b-y)*k/n,w,w,c) end
end
local function fur(x,y,w)
 oval(x,y,w,3,8) oval(x,y-1,w,2,10)
 for j=-w+1,w-1,2 do
 local d=(j+w)%3
 line(x+j,y-2,x+j-1,y+d,9)
 line(x+j,y-2,x+j+1,y+d-1,11)
 end
 line(x-w+1,y-2,x+w-1,y-2,11)
end
local function feather(x,y,dx,dy)
 line(x,y,x+dx,y+dy,25) line(x,y-1,x+dx,y+dy-1,27)
 line(x+dx*.33,y+dy*.33-2,x+dx*.78,y+dy*.78-2,28)
 p(x+dx*.5,y+dy*.5,28)
end
local sheet=Image(640,768,ColorMode.RGB)
local poses=Image(8*64,3*64,ColorMode.RGB)
local index=0
for d=0,2 do
for act,count in ipairs({8,8,4,4,6,6,4}) do
local first=index+1
for k=0,count-1 do
 index=index+1
 if index>1 then s:newEmptyFrame() end
 s.frames[index].duration=({.17,.085,.045,.055,.07,.08,.05})[act]
 local part={}
 local function layer(i) if not part[i] then part[i]=Image(64,64,ColorMode.RGB) end im=part[i] end
 local run,dash,shoot,recall,clone,swap=act==2,act==3,act==4,act==5,act==6,act==7
 local side,back=d==1,d==2
 local phase=2*math.pi*k/count
 local swing=run and math.sin(phase) or 0
 local bob=run and ({0,1,0,-1,0,1,0,-1})[k+1] or dash and 3 or (recall or clone) and -1 or swap and -2 or k>=3 and k<6 and 1 or 0
 local lean=side and (dash and 8 or run and 3 or shoot and 2 or 0) or 0
 local wind=rnd(math.sin(phase+.3)*(act==1 and 1 or 1.5))
 local speed=dash and 10 or run and 5 or 0
 local function limb(x,y,u,v,a,b)
 stroke(x,y,u,v,2,1) stroke(x,y,u,v,1,a) line(x-1,y,u-1,v,b)
 end
 X=31 Y=33+bob
 layer(2)
 local function boot(sign)
 local hip=side and 0 or sign*3
 local step=rnd(sign*swing*10)
 local foot=side and (run and step or sign*3) or sign*5
 local knee=side and (run and rnd(step*.55)+3 or sign*2) or sign*4
 local lift=run and math.max(0,rnd(-sign*math.cos(phase)*7)) or 0
 local ky=12-rnd(lift*.5)
 local ground=25-bob-lift+(side and (sign==-1 and -1 or 0) or rnd(sign*swing*2)*(back and -1 or 1))
 if dash then foot=side and (sign==1 and 6 or -15) or sign*6 knee=side and (sign==1 and 9 or -6) or sign*4 ky=8 ground=sign==1 and 20 or 17 end
 limb(hip,0,knee,ky,sign==1 and 3 or 2,4)
 limb(knee,ky,foot,ground-1,29,30)
 line(knee-1,ky+2,knee+1,ky+2,31)
 line(knee,ky+4,foot,ground-3,2) line(knee-1,ky+3,foot-1,ground-2,13) p(foot,ground-3,31)
 local toe=side and 3 or sign*2
 line(foot-1,ground-1,foot+1,ground-1,29)
 line(foot-1,ground,foot+1,ground,1)
 line(foot,ground-1,foot+toe,ground,30)
 line(foot-1,ground+1,foot+toe,ground+1,1)
 p(foot-1,ground-2,14)
 end
 boot(-1) boot(1)
 X=31+lean Y=14+bob
 layer(1)
 local mir=side and -1 or 1
 local function hair(c,t) for l=1,#t,2 do t[l]=mir*t[l] end poly(c,t) end
 local tip=8+wind-speed
 hair(1,{0,-7,4,-10,8,-9,11,-6,13+speed,tip,10+speed,tip-2,10+speed,tip+2,6,-3,3,-5})
 hair(13,{1,-7,4,-9,8,-8,10,-6,12+speed,tip-2,9+speed,tip-5,10+speed,tip,6,-4})
 hair(15,{2,-7,5,-9,9,-7,12+speed,tip-3,9,-5,6,-6})
 hair(14,{4,-6,8,-5,10+speed,tip-1,7,-3})
 line(3*mir,-8,5*mir,-5,22) p(3*mir,-8,24)
 local function arm(sign)
 local x=(side and 0 or sign*6)
 local elbow=side and -3+rnd(sign*swing*5) or sign*8
 local ax=side and -1+rnd(sign*swing*10) or sign*9
 local ay=16+rnd(sign*swing*2)
 local ey=10
 if run and side then ay=11-rnd(sign*swing*4) ax=ax+4 end
 if dash then ax=side and -17 or sign*15 ay=8 elbow=rnd(ax*.5) ey=7 end
 if shoot and sign==1 then
 ax=side and ({11,18,16,10})[k+1] or ({8,14,12,10})[k+1]
 ay=back and -3 or side and 4 or 9
 elbow=rnd((ax+x)*.5) ey=ay+1
 elseif recall or clone or swap then
 local z=recall and 17-2*k or clone and 8+k*2 or 17
 ax=side and (sign==1 and z or -z+3) or sign*z
 ay=recall and 2+k or clone and 8-k*2 or 2
 elbow=rnd((ax+x)/2) ey=6+rnd(ay*.5)
 end
 limb(x,5,elbow,ey,4,6)
 limb(elbow,ey,ax,ay,5,6)
 local a,b=rnd(ax*.78+elbow*.22),rnd(ay*.78+ey*.22)
 oval(a,b,2,2,9) line(a-2,b-1,a+1,b-1,11) line(a-1,b,a+2,b,10)
 oval(ax,ay+1,1,1,2) p(ax,ay+1,6)
 if sign==1 then
 if shoot then feather(ax,ay+1,side and 5 or 6,back and -7 or side and -1 or 5)
 elseif not run and not dash then feather(ax,ay+1,4,6) end end
 end
 arm(-1)
 layer(3)
 local h=side and -speed-lean or wind
 local w=side and 6 or 9
 local b=-lean
 poly(1,{-6,3,6,3,b+4,14,b+6,20,h+w,29,h+2,32,h,29,h-3,32,h-w,29,b-5,18,b-4,14})
 poly(3,{-5,4,5,4,b+3,14,b+5,20,h+w-1,28,h+2,30,h,26,h-3,31,h-w+1,29,b-4,18,b-3,14})
 poly(5,{-5,4,1,5,b,14,b+1,19,h-3,30,h-w+2,28,b-4,17})
 poly(6,{-5,5,-2,7,b-2,14,b-4,10})
 line(b-3,17,h-w+2,27,6)
 line(b+3,17,h+3,27,2) line(b+4,20,h+5,26,4)
 line(b-2,18,h-4,26,4)
 line(b-3,21,h-5,24,7)
 for z=-w+2,w-1 do
 local v=29-rnd(math.abs(z)*.22)+math.abs(z)%2
 line(h+z,v-1,h+z,v+1,8) p(h+z,v-1,10) if z%3==0 then p(h+z,v,11) end
 end
 if back then
 poly(2,{-5,4,5,4,4,9,0,12,-4,9})
 line(-3,7,0,10,7) line(0,10,3,7,7) p(0,8,11)
 else
 local zip=side and 3 or 0
 line(zip,4,b+zip,16,2) line(b+zip,16,h+zip,28,2)
 line(zip-1,5,b+zip-1,14,7)
 for j=7,13,3 do p(zip+1+rnd(b*j/16),j,15) end
 end
 line(b-4,15,b+4,15,1) line(b-4,14,b+4,14,30)
 box(b-4,14,3,4,29) line(b-4,14,b-2,14,31) p(b-3,15,15)
 p(b+1,14,10) p(b+2,15,14)
 layer(back and 1 or 4) arm(1)
 layer(3)
 oval(0,4,7,3,8)
 for z=-7,7 do
 local y=3-rnd(math.abs(z)*.25)
 line(z,y,z,y+3+math.abs(z)%2,9)
 line(z,y,z,y+1+math.abs(z)%3,11)
 end
 if not back then line(-2,4,3,4,3) line(-1,5,2,5,4) p(1,6,27) end
 layer(5)
 oval(0,-2,5,6,1) oval(0,-3,5,5,13) oval(0,-4,4,4,16)
 if back then
 poly(14,{-5,-4,5,-5,5,1,3,0,2,3,0,2,-3,3,-5,1})
 poly(16,{-4,-5,3,-6,4,-3,2,1,1,-1,-1,1,-4,-1})
 else
 local dx=side and 2 or 0
 oval(dx,-1,4,4,19) oval(dx,-1,3,4,20) box(dx-2,-3,5,5,21)
 line(dx-1,2,dx+1,2,20) p(dx+1,1,18)
 if side then
 poly(13,{-5,-3,1,-7,3,-5,1,-2,-2,3,-5,1})
 poly(16,{-5,-4,-1,-7,2,-6,-2,-1,-4,2})
 line(-4,-2,-4,1,15) p(0,0,26)
 else
 poly(13,{-5,-4,0,-6,-1,-3,-4,-1,-5,3})
 poly(16,{-5,-4,-2,-7,0,-7,-4,-2,-5,0})
 poly(13,{0,-6,4,-5,5,2,3,-2})
 line(1,-6,4,-3,16)
 end
 layer(6)
 local function lens(x)
 line(x-1,-2,x+1,-2,1) line(x-1,-1,x+1,-1,26)
 line(x-1,0,x+1,0,22) p(x,-1,act==1 and k==6 and 13 or 27)
 end
 if side then line(0,-1,6,-1,22) lens(4) else lens(-2) lens(2) p(0,-1,23) end
 line(3,-3,4,-5,23) p(4,-4,24)
 end
 layer(5) line(-4,-5,-2,-7,17)
 layer(6)
 if recall or clone or swap then
 for j=0,4 do
 local a=phase+j*1.257
 local r=recall and 23-3*k or swap and 19-2*k or 11+2*k
 local x,y=rnd(r*math.cos(a)),rnd(9+r*.69*math.sin(a))
 if j%2==0 then feather(x,y,rnd(-4*math.sin(a)),rnd(4*math.cos(a)))
 else line(x,y-2,x,y+2,26) line(x-1,y,x+1,y,27) p(x,y,28) end
 end
 end
 if dash then for j=0,2 do
 local x=side and -17 or j*8-8
 local y=side and j*6+5 or back and 25 or -5
 line(x,y,x+(side and -7 or 0),y+(side and 0 or back and 6 or -6),j==1 and 27 or 15)
 end end
 local frame=Image(64,64,ColorMode.RGB)
 for i=1,6 do if part[i] then s:newCel(layers[i],index,part[i]) frame:drawImage(part[i]) end end
 sheet:drawImage(frame,Point((index-1)%10*64,math.floor((index-1)/10)*64))
 if k==1 then poses:drawImage(frame,Point((act-1)*64,d*64)) end
 end
 local tag=s:newTag(first,index) tag.name=({"Idle","Run","Dash","Throw","Recall","Clone","Swap"})[act]..({"Front","Side","Back"})[d+1]
end end
s:saveAs(dir.."Owl.aseprite") s:close()
sheet:saveAs("Assets/Sprites/Player/Owl/OwlMotion.png")
local show=Sprite(512,192,ColorMode.RGB)
show:newCel(show.layers[1],1,poses) show:resize(1536,576) show:saveCopyAs(dir.."Poses.png") show:close()
print(index)
local demo=Sprite(192,64,ColorMode.RGB)
for j=0,39 do
 if j>0 then demo:newEmptyFrame() end
 local m=Image(192,64,ColorMode.RGB)
 m:clear(pc.rgba(53,66,79,255))
 for d=0,2 do local n=j+d*40
 m:drawImage(Image(sheet,Rectangle(n%10*64,math.floor(n/10)*64,64,64)),Point(d*64,0))
 end
 demo:newCel(demo.layers[1],j+1,m)
 demo.frames[j+1].duration=j<8 and .17 or j<16 and .1 or .09
end
demo:resize(576,192)
demo:saveCopyAs(dir.."OwlPreview.gif")
demo:close()
