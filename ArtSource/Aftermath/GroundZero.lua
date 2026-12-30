local C={}
C[0]=app.pixelColor.rgba(6,6,13,255)
C[1]=app.pixelColor.rgba(12,13,22,255)
C[2]=app.pixelColor.rgba(17,21,30,255)
C[3]=app.pixelColor.rgba(25,31,41,255)
C[4]=app.pixelColor.rgba(36,44,54,255)
C[5]=app.pixelColor.rgba(48,58,69,255)
C[6]=app.pixelColor.rgba(66,78,87,255)
C[7]=app.pixelColor.rgba(86,97,106,255)
C[8]=app.pixelColor.rgba(114,128,134,255)
C[9]=app.pixelColor.rgba(146,155,151,255)
C[10]=app.pixelColor.rgba(181,181,163,255)
C[11]=app.pixelColor.rgba(32,24,32,255)
C[12]=app.pixelColor.rgba(56,35,42,255)
C[13]=app.pixelColor.rgba(92,53,51,255)
C[14]=app.pixelColor.rgba(129,70,53,255)
C[15]=app.pixelColor.rgba(175,98,56,255)
C[16]=app.pixelColor.rgba(205,140,80,255)
C[17]=app.pixelColor.rgba(236,192,122,255)
C[18]=app.pixelColor.rgba(255,233,166,255)
C[19]=app.pixelColor.rgba(35,13,27,255)
C[20]=app.pixelColor.rgba(64,15,32,255)
C[21]=app.pixelColor.rgba(104,17,42,255)
C[22]=app.pixelColor.rgba(152,21,46,255)
C[23]=app.pixelColor.rgba(204,25,54,255)
C[24]=app.pixelColor.rgba(255,48,69,255)
C[25]=app.pixelColor.rgba(255,114,104,255)
C[26]=app.pixelColor.rgba(255,193,160,255)
C[27]=app.pixelColor.rgba(25,21,36,255)
C[28]=app.pixelColor.rgba(45,34,56,255)
C[29]=app.pixelColor.rgba(73,48,71,255)
C[30]=app.pixelColor.rgba(113,64,90,255)
C[31]=app.pixelColor.rgba(24,96,106,255)
C[32]=app.pixelColor.rgba(73,151,151,255)
C[33]=app.pixelColor.rgba(152,217,194,255)
math.randomseed(41)
local r=math.random
local s,img
function init(w,h)
 s=Sprite(w,h)
 img=Image(w,h)
end
function p(x,y,c)
 if x>=0 and y>=0 and x<img.width and y<img.height then img:drawPixel(math.floor(x),math.floor(y),C[c]) end
end
function line(x,y,a,b,c,w)
 local n=math.max(1,math.abs(x-a),math.abs(y-b))
 for i=0,n do for j=0,w-1 do p(x+(a-x)*i/n,y+(b-y)*i/n+j,c) end end
end
function save(n)
 s:newCel(s.layers[1],1,img)
 s:saveAs(n..".aseprite") s:saveCopyAs(n..".png") s:close()
end
init(480,128)
for i=1,65 do
 local x=r(20,460) local y=64 local d=r(0,1)*2-1
 for j=1,5 do local a=x+r(-19,19) local b=y+d*r(4,11)
 line(x,y,a,b,20,2) line(x,y,a,b,23,1) x=a y=b end
end
for x=0,479 do
 local a=math.sin(x/480*math.pi)
 local y=64+a*(math.sin(x*.058)*7+math.sin(x*.21)*2+math.sin(x*.017)*5)
 local w=a*(17+math.sin(x*.09)*4+math.sin(x*.041)*3)
 for j=-52,52 do
 local d=(math.abs(j)-w)/(a+.04)
 if d<14+r(4) then p(x,y+j,d< -3 and 0 or d<0 and 20 or d<2 and 26 or d<5 and 24 or d<9 and 23 or d<12 and 21 or 19) end
 end
 if r(8)==1 then p(x,y+r(-9,9),23) end
end
save("Horizon")
for i=1,8 do
 init(36,24)
 local c=({5,13,7,28,4,6,12,8})[i]
 for j=1,34 do local x=r(4,18) local y=r(9,15) line(x,y,x+r(2,7),y,19,1) end
 local function limb(x,y,a,b,k,w)
 line(x,y+1,a,b+1,0,w+1) line(x,y,a,b,k,w) line(x,y,a,b,3,1) end
 local y=r(6,14)
 limb(17,11,24,y,3,4) limb(24,y,31,y+2,4,3) limb(30,y+1,34,y+1,1,4)
 limb(17,13,23,16,4,4) limb(23,16,29,20,3,3) limb(29,20,32,19,1,3)
 limb(10,9,16,4,c,3) limb(16,4,12,1,c,2)
 limb(8,8,18,10,c,7)
 limb(10,13,9,18,c,3) limb(9,18,r(1,7),20,c,2)
 limb(3,9,7,9,14,5) line(2,8,6,8,2,4) line(3,8,6,8,6,1)
 line(16,10,15,16,1,1) line(10,10,14,11,20,2)
 save("Fallen"..i)
end
init(74,54)
for i=1,46 do
 local x=r(8,65) local y=r(7,44) local w=r(3,10)
 line(x,y,x+w,y-2,1,6) line(x,y,x+w,y-2,r(3,6),3) line(x,y,x+w,y-2,7,1)
 if i%7==0 then line(x,y,x-5,y-10,13,2) end
end
save("Spall")
