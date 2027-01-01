const fs=require('fs'),z=require('zlib'),id=require('crypto').randomUUID;
const {sin,cos,PI}=Math, pal='171424 292338 403651 57465c 948698 c6bfd7 f4ecfa ffc6a6 d78f80 242942 363963 52578e 727eb6 52547b 8189b9 abb6e5 dbe3ff 740c46 d51a76 ff53ac ffa5ed 5098dd 96edff 16182a 372737 674455 ccc4cc fff5f4'.split(' ').map(h=>Buffer.from(h,'hex'))
function png(w,h,fn){
 const int=n=>{let b=Buffer.alloc(4);b.writeUInt32BE(n);return b}
 const chunk=(s,b)=>{let t=Buffer.concat([Buffer.from(s),b]);return Buffer.concat([int(b.length),t,int(z.crc32(t))])}
 let data=Buffer.alloc((3*w+1)*h)
 for(let y=0;y<h;y++)for(let x=0;x<w;x++)data.set(fn(x,y),y*(3*w+1)+1+3*x)
 return Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',Buffer.concat([int(w),int(h),Buffer.from([8,2,0,0,0])])),chunk('IDAT',z.deflateSync(data)),chunk('IEND',Buffer.alloc(0))])
}
const size=1024, tile=160, pixels=Buffer.alloc(size*size*3),rgb=h=>typeof h=='number'?[...pal[h]]:typeof h=='string'?[...Buffer.from(h,'hex')]:h
let cell=0
function put(x,y,color,alpha=1){
 x=Math.round(x);y=Math.round(y);if(x<0||x>=tile||y<0||y>=tile)return
 let i=3*((Math.floor(cell/6)*tile+y)*size+cell%6*tile+x)
 let c=rgb(color);for(let k=0;k<3;k++)pixels[i+k]=Math.min(255,Math.max(0,Math.round(pixels[i+k]*(1-alpha)+c[k]*alpha)))
}
function wash(a,b,c=0){
 for(let y=0;y<160;y++)for(let x=0;x<160;x++)put(x,y,rgb(a).map((v,i)=>v+(rgb(b)[i]-v)*y/160+c*sin(.053*x+.013*y)))
}
function paint(c,points,a=1){
 let ys=points.map(p=>p[1])
 for(let y=Math.ceil(Math.min(...ys));y<=Math.max(...ys);y++){
 let xs=[]
 points.forEach(([x0,y0],i)=>{let [x1,y1]=points[(i+1)%points.length];if((y0>y)!=(y1>y))xs.push(x0+(y-y0)*(x1-x0)/(y1-y0))})
 xs.sort((a,b)=>a-b)
 for(let j=0;j<xs.length;j+=2)for(let x=Math.ceil(xs[j]);x<xs[j+1];x++)put(x,y,c,a)
 }
}
function dot(c,x,y,w,h=w,a=1){for(let j=-h;j<=h;j++)for(let i=-w;i<=w;i++)if(i*i/(w*w)+j*j/(h*h)<=1)put(x+i,y+j,c,a)}
for(cell=0;cell<28;cell++){
 let c=rgb(cell)
 wash(c.map(t=>t*1.14+3),c.map(t=>t*.82),4)
 if([0,1,2,9,10,11,12].includes(cell)){
 for(let x=6;x<160;x+=25){
 paint(0,[[x-3,160],[x+5,95],[x+4,133],[x+13,160]],.28)
 paint(12,[[x-7,160],[x+4,98],[x-3,154]],.23)
 }
 paint(0,[[0,0],[160,0],[160,24],[111,12],[83,38],[42,18],[0,29]],.33)
 for(let x=0;x<150;x+=37){
 paint(0,[[x,53],[x+31,60],[x+12,69],[x+33,64],[x+29,83],[x+7,85],[x+21,67]],.27)
 paint(12,[[x,52],[x+30,57],[x+18,59]],.25)
 }
 }
 if(cell==6||cell==5){
 wash(cell==6?'fffaff':'ece4fa',cell==6?'c9bad9':'978aac')
 for(let x=0;x<170;x+=16)paint(27,[[x-20,2],[x+5,110],[x+1,60],[x+13,104],[x+4,6]],.57)
 }
 if(cell>=13&&cell<=16){
 wash(c.map(v=>v*1.21),c.map(v=>v*.68),8)
 for(let x=-15;x<185;x+=19){
 paint(9,[[x,0],[x+10,47],[x-6,139],[x+2,49]],.13)
 paint(16,[[x+2,20],[x+13,49],[x-2,116],[x+16,46]],.32)
 paint('f1f3ff',[[x,57],[x+14,51],[x+12,62],[x+5,60],[x+3,66]],.28)
 }
 }
 if([4,26].includes(cell)){wash(27,4);paint(3,[[0,83],[160,31],[160,90],[0,133]],.77);paint(27,[[0,139],[160,96],[160,107],[0,143]])}
 if([24,25].includes(cell)){
 wash('654658','251c2c');for(let x=0;x<160;x+=8)for(let y of [16,140])paint(4,[[x,y],[x+5,y],[x+5,y+2],[x,y+2]],.6)
 }
}
cell=28;wash('bc706d','ffd0b1')
paint('ffceb0',[[21,36],[136,36],[151,118],[80,155],[13,118]])
paint('f3a899',[[22,61],[77,28],[119,53],[111,28],[24,18]],.57)
for(let s of [-1,1]){
 let draw=(c,p,a)=>paint(c,p.map(([x,y])=>[80+s*x,y+(s==1?-1:0)]),a)
 draw('e88989',[[11,103],[52,92],[51,106],[25,108]],.39)
 draw('985d70',[[6,80],[44,70],[36,92],[12,87]],.45)
 draw('433756',[[7,71],[33,59],[45,62],[34,63],[12,74]])
 draw('ffeff0',[[10,83],[40,76],[34,91],[16,92]])
 let x=80+22*s-1,y=s==1?84:85
 dot('282249',x,y,9,9);dot('3872c2',x,y+1,7,7);dot('81ddff',x,y+4,6,3);dot(0,x,y-1,4,5)
 draw('17142d',[[7,80],[34,74],[45,73],[38,80],[26,79],[10,84]])
 draw('603147',[[16,92],[35,90],[39,86],[36,92]])
 dot(27,x-3,y-3,2);dot(27,x+4,y+2,1)
}
paint('db8e78',[[80,89],[74,103],[82,105],[78,101]])
paint('883e4e',[[69,117],[81,116],[91,114],[88,117],[75,118]])
paint('f0a08a',[[75,121],[88,119],[82,123]])
cell=29;wash('ff9ff1','e10075');paint('fff1fd',[[0,79],[160,74],[160,84],[0,82]])
cell=30;wash('ff7de1','ed35af');cell=31;wash('fffaff','ffcbff')
const sample=(x,y)=>{let i=(size*Math.floor(y)+Math.floor(x))*3;return pixels.subarray(i,i+3)}
let atlas=png(size,size,sample)
let glow=png(size,size,(x,y)=>Math.floor(y/160)*6+Math.floor(x/160)>=29&&Math.floor(y/160)*6+Math.floor(x/160)<=31&&x<960?sample(x,y):[0,0,0])
function coord(p,m,part,name){
 let [x,y,z]=p
 let k=part=='Face'?28:name=='Featherblades'?(m==20?31:m==19?30:29):m
 let low=0,high=190,w=42
 if(k==28){w=16;low=141;high=174}
 else if(name=='Head'){low=140;high=180;w=18}
 else if(name=='Ponytail'){low=145;high=191;x-=20;w=21}
 else if(name.startsWith('Arm')){x-=Math.sign(x)*26;low=86;high=140;w=15}
 else if(name.startsWith('Leg')){low=0;high=86;w=22}
 else if(k==6||k==5){low=126;high=145}
 else if(k==24||k==25||k==26){low=95;high=104}
 else if(k>=29){low=73;high=106;x+=44;w=18}
 else {low=41;high=141}
 let bound=t=>Math.max(3,Math.min(156,t))
 return [k%6*160+bound(80+75*x/w),Math.floor(k/6)*160+bound(5+150*(high-y)/(high-low))]
}
let model={meta:{format_version:'5.0',model_format:'free',box_uv:false},name:'Owl',resolution:{width:1024,height:1024},outliner:[],groups:[],elements:[],textures:[{name:'OwlPaint.png',uuid:id(),id:'0',width:1024,height:1024,uv_width:1024,uv_height:1024,internal:true,source:'data:image/png;base64,'+atlas.toString('base64')}]}
let tris=[],g,e,sc=a=>a.map(v=>+(v*.16).toFixed(5))
function group(name,x,y,z=0){g={name,origin:sc([x,y,z]),uuid:id(),children:[]};model.groups.push(g);model.outliner.push({uuid:g.uuid,children:g.children})}
function part(name){e={name,uuid:id(),type:'mesh',origin:g.origin,vertices:{},faces:{}};g.children.push(e.uuid);model.elements.push(e)}
function tri(a,b,c,m){
 let pts=[a,b,c],u=8*(m%8)+4,v=8*(m>>3)+4,uv={},keys=pts.map((p,i)=>{
 let k=p.key??=(Object.keys(e.vertices).length).toString(36).padStart(4,'0')
 e.vertices[k]=sc(p).map((v,j)=>v-e.origin[j]);uv[k]=coord(p,m,e.name,g.name);return k})
 e.faces[Object.keys(e.faces).length.toString(36).padStart(4,'0')]={vertices:keys,uv,texture:0};tris.push({pts,m,name:g.name,tex:keys.map(k=>uv[k]),part:e.name,keys,e})
}
function quad(a,b,c,d,m){tri(a,b,c,m);tri(a,c,d,m)}
function loft(m,rows,n=8){
 let prev
 for(let [y,x,z,w,d=w] of rows){
 let r=Array.from({length:n},(_,i)=>{let t=(i+.5)*2*PI/n;return [x+w*sin(t),y,z+d*cos(t)]})
 for(let i=0;i<n;i++){let j=(i+1)%n;if(prev)quad(prev[i],prev[j],r[j],r[i],m);else tri([x,y,z],r[j],r[i],m)}
 prev=r
 }
 let [y,x,z]=rows.at(-1);prev.forEach((p,i)=>tri([x,y,z],p,prev[(i+1)%n],m))
}
function line(a,b,r,m){
 let d=b.map((v,i)=>v-a[i]),unit=v=>v.map(t=>t/Math.hypot(...v)),cross=([x,y,z],[u,v,w])=>[y*w-z*v,z*u-x*w,x*v-y*u]
 let u=unit(cross(d,Math.abs(d[2])<.9*Math.hypot(...d)?[0,0,1]:[1,0,0])),v=unit(cross(d,u))
 let ring=p=>[0,1,2,3].map(i=>p.map((t,j)=>t+r*(u[j]*cos(i*PI/2)+v[j]*sin(i*PI/2))))
 let f=ring(a),h=ring(b);for(let i=0;i<4;i++){let j=(i+1)%4;quad(f[i],f[j],h[j],h[i],m)}
}
function patch(x,y,z,w,h,m){quad([x-w,y-h,z],[x+w,y-h,z],[x+w,y+h,z],[x-w,y+h,z],m)}
function fur(x,y,z,r,i){
 let t=i*(r>4?.2992:.785),j=sin(i*7.6),a=sin(t),b=cos(t)
 r*=1+.17*j
 let v=(k,h,l)=>[x+r*(k*b+l*a),y+r*h,z+r*(l*b-k*a)]
 let top=v(-.25,1.02,0),tip=v(.52*j,-1.23-.45*cos(i*4),1.08),ridge=v(.08,-.13,1.38)
 let ring=[v(-1.04,.2,.3),top,v(1.06,.22,.35),v(.83,-.53,.81),tip,v(-.7,-.54,.56)]
 for(let k=0;k<6;k++){let a=ring[k],b=ring[(k+1)%6];tri(ridge,b,a,k==4?5:6);tri(v(0,-.4,-.92),a,b,5)}
}
group('Harness',0,96);part('Tactical knit')
loft(1,[[87,0,0,15,10],[98,0,0,14,10],[110,0,0,12,8],[125,0,1,17,12],[135,0,0,19,9],[141,0,0,7,6],[148,0,0,6,6]])
loft(0,[[135,0,0,8],[144,0,0,7]])
part('Belts')
for(let y of [100,109]){
 loft(24,[[y-3,0,0,16,11],[y+3,0,0,16,11]])
 patch(0,y,11.3,4,2.8,26);patch(0,y,11.5,2.8,1.8,24);patch(1,y,11.7,1.7,.45,5)
}
line([-11,136,10],[11,111,12],2.7,24);patch(-1,125,14,2,2,4)
part('Storm coat')
function panel(y,w,d,angle,mat,trim=false){
 let r=Array.from({length:15},(_,i)=>{let t=angle+(2*PI-2*angle)*i/14;return [w*sin(t),y+Math.abs(i-7)*Math.max(0,95-y)*.014,d*cos(t)-2]})
 if(panel.last)for(let i=0;i<14;i++){
 let a=panel.last[i],b=panel.last[i+1],c=r[i+1],d=r[i]
 quad(a,b,c,d,trim?mat:i%4==1?10:mat);quad(...[d,c,b,a].map(([x,y,z])=>[x*.98,y,z*.98]),9)
 }
 panel.last=r;return r
}
let hem=panel(44,34,25,.68,11)
panel(47,33,24,.68,6,true);panel(49,33,24,.68,10,true);panel(51,32,24,.68,6,true)
let waist=panel(98,18,15,.47,11);panel(111,15.6,13,.44,11),chest=panel(127,21,17,.4,11);panel(138,18,14,.32,11)
for(let k of [0,14]){
 line(hem[k],waist[k],1.3,5);line(waist[k],chest[k],1.25,5)
}
part('Field kit')
patch(0,99,15,4,2.8,26);patch(0,99,15.2,2.8,1.8,24);patch(1,99,15.4,1.7,.45,5)
loft(24,[[96,0,-2,19.5,17],[102,0,-2,19,17]],12)
for(let s of [-1,1]){
 loft(25,[[91,s*12,-16,5.3,3],[101,s*12,-16,5.5,3]],6)
 loft(24,[[96,s*12,-16,5.8,3.7],[101,s*12,-16,5.8,3.7]],6)
 line([s*12,98,-20],[s*12,95,-20],1,4)
 line([s*13,96,11],[s*19,67,16],1,17)
 line([s*14,94,11],[s*15,88,12],.8,19)
 line([s*11,105,12],[s*9,124,14],.65,18)
}
for(let j=0;j<14;j++){
 let t=.68+(2*PI-1.36)*(j+.5)/14
 let a=3.6+cos(j*3)*2
 function edge(t,y){return [(32.35-.31*y)*sin(t),50+y+Math.abs(j-6.5)*.61,(24.35-.19*y)*cos(t)-2]}
 quad(edge(t-.044,0),edge(t+.044,0),edge(t+.044,a),edge(t-.044,a),6)
}
part('Snow mantle')
for(let i=0;i<21;i++){let t=i*.2992;fur(19*sin(t),136-3*cos(t),13*cos(t)-2,5.6+sin(i*4),i)}
part('Owl insignia')
for(let s of [-1,1]){
 for(let j=0;j<3;j++)line([s*2,121-j*2,-19.5],[s*(10-j*2),126-j*3,-19.5],1,6)
 line([s*4,124,-20],[0,115,-20],1,6)
}
for(let s of [-1,1]){
 let x=s*10,side=s<0?'R':'L'
 group('Leg '+side,s*8,93);part('Shorts and stockings')
 loft(7,[[74,x,0,7],[89,x*.82,0,8]])
 loft(0,[[81,x,0,8.2,9],[95,x*.74,0,9,10]])
 loft(1,[[15,x*1.25,0,4.5],[35,x*1.15,-1,6.2],[49,x,1.6,5.2],[58,x,1,6.1],[75,x*.94,0,8.2,8.9]])
 loft(24,[[69,x,0,8.2,9],[74,x,0,8.3,9]])
 patch(x,71,8.7,1.4,2.3,4)
 part('Laced boots')
 x*=1.24
 for(let [a,b,m,w] of [[0,2.5,17,7.3],[2.5,4,5,7.4],[4,9,1,7.2]])loft(m,[[a,x,4,w,12],[b,x,4,w,12]])
 loft(1,[[8,x,4,7,12],[14,x,1,6,8],[23,x,0,6,6]])
 for(let j=0;j<3;j++)for(let q of [-1,1])line([x+q*3,11+j*3,12-j*1.8],[x-q*3,14+j*3,10-j*1.8],.59,18)
 for(let i=0;i<8;i++)fur(x+5*sin(i*.785),23,5*cos(i*.785),3,i)
 group('Arm '+side,s*19,133);part('Parka sleeve')
 loft(11,[[104,s*28,0,7],[109,s*28,0,9.6],[116,s*25,0,7],[128,s*21,0,8.4],[136,s*17,0,4]])
 loft(10,[[103,s*28,0,8],[108,s*28,0,10]])
 part("Bracer");loft(1,[[87,s*31,2,4],[105,s*28,0,5]])
 for(let i=0;i<8;i++)fur(s*30+5*sin(i*.785),96,1+5*cos(i*.785),3.1,i)
 part('Fingerless glove')
 loft(0,[[80,s*32,3,3,4],[86,s*32,2,4,5],[92,s*30,1,3.8]])
 for(let i=0;i<3;i++)line([s*32,81,i*2.5],[s*(31.5+(i-1)*.92),76.8+i*.58,i*3.6-1],1.05,7)
 line([s*30,86,5],[s*28,81,8],1.6,1)
 part("Chevron");line([s*25,125,7],[s*25,117,7],1,6);line([s*21,125,7],[s*25,121,7],1,6);line([s*29,125,7],[s*25,121,7],1,6)
}
group('Head',0,144);part('Face')
loft(7,[[143.5,0,5,2.4,4],[147.5,0,2.7,8.35,9.6],[154,0,1,12.5,12.5],[164,0,1,13,12],[172,0,0,10,9]],10)
part('Expression')
for(let s of [-1,1]){
 let frame=[[1,157.6,14],[10.75,159.5,11.4],[9.4,153.6,12.5],[2.5,153,14]].map(([x,y,z])=>[s*x,y,z])
 frame.forEach((v,i)=>line(v,frame[(i+1)%4],.46,17))
 line(frame[1],[s*13,158,1],.54,17)
}
line([-2,157,14],[2,157,14],.55,17)
tri([-1.2,151.8,12],[1.2,151.8,12],[0,155,13.4],8)

part('Silver bob')
loft(13,[[143,0,-5,9,6],[150,0,-5,14,9],[163,0,-3,15,12],[172,0,-1,13,12],[177,0,0,7,7],[178,0,0,2,2]],10)
for(let s of [-1,1]){
 loft(14,[[s<0?138:143,s*10,5,.18],[149,s*13,5,3.5,5],[162,s*12,4,4.5,7],[171,s*8,4,6,7],[176,s*4,2,4,5]],6)
 loft(15,[[s<0?146:156,s*(s<0?10:15),11,.1],[162,s*(s<0?8.5:10),11,4.6,3.5],[169,s*5.8-1.6,10,6.6,4.7],[175,s*4-1.7,6,5.6,5],[178,s*2,2,.8]],7)
 loft(16,[[162,s*11,14,.1],[170,s*6,14,1.7,.85],[175,s*3,11,.2]],5)
}
line([8,162,15],[12,168,12],1.45,17);line([8,162,16],[12,168,13],.6,19)
part('Nape layers')
for(let i=-2;i<=2;i++){
 let x=i*5
 loft(i%2?13:14,[[141+Math.abs(i)*2+sin(i*4)*2,x*.81-2,-13+Math.abs(i),.18],[156,x,-16+Math.abs(i)*1.5,4,3],[168,x*.85+3,-14+Math.abs(i),4,3],[176,x*.46,-7,2,2]],5)
}
group('Ponytail',7,173,-8);part('Tie')
loft(17,[[170,7,-8,5],[177,9,-10,5]])
part('Swept plumes')
for(let i=0;i<4;i++){
 let x=27+i*3,z=-8-i*4
 loft([15,14,13,14][i],[[145+i*7,x-5+i*1.35,z-9,.12],[164+i*3,x+1,z,3.6,3],[176+i*2,x-4,z,6,4.6],[181+i,x-9,z,7,5],[186+i,x-12,z,2,2]],6)
}
loft(15,[[172,8,-9,3],[179,12,-10,7,7],[184,16,-11,7,7],[187,19,-12,4,4]],7)
group('Featherblades',-31,84,6);part('Rose quills')
for(let i=0;i<3;i++){
 let x=-42-i*4,y=81+i*8,z=8+i*2,dx=6-i*1.6,dy=3+i*2.7
 line([x+dx,y-dy,z],[x-dx,y+dy,z],.41,20)
 for(let s of [-1,1]){
 for(let j=-1;j<2;j++){
 let f=j*.34
 line([x+dx*f,y-dy*f,z+.1],[x+dx*(f+.22)+s*dy*.22,y-dy*(f+.22)+s*dx*.22,z],.22,20)
 }
 let a=[x+dx,y-dy,z],b=[x+dy*.3*s,y+dx*.3*s,z-.6],c=[x-dx,y+dy,z],d=[x,y,z]
 for(let p of [[a,b,d],[d,b,c]]){tri(...p,s==1?18:19);tri(...p.reverse(),s==1?18:19)}
 }
}
function shape([x,y,z],name,part,combat){
 let side=name.endsWith('R')?-1:1
 function rot(a,b,c,px,py,pz){
 x-=px;y-=py;z-=pz
 ;[y,z]=[y*cos(a)-z*sin(a),y*sin(a)+z*cos(a)]
 ;[x,z]=[x*cos(b)+z*sin(b),z*cos(b)-x*sin(b)]
 ;[x,y]=[x*cos(c)-y*sin(c),y*cos(c)+x*sin(c)]
 x+=px;y+=py;z+=pz
 }
 if(name=='Harness'&&['Storm coat','Field kit'].includes(part)&&y<99){
 let f=Math.max(0,(99-y)/55)
 let a=Math.atan2(x,z)
 x=x*(1+.12*f)+f*f*((combat?17:5)+2*sin(a*7))
 z=z*(1+.13*f)-f*f*(combat?16:6)+f*1.6*cos(a*7)
 y+=f*f*(3*sin(a*3)+4*sin(a)+(combat?8:1))
 }
 if(name=='Head'||name=='Ponytail'){
 if(name=='Ponytail')rot(-.18,combat?.36:.05,combat?.38:.12,8,174,-9)
 rot(combat?.13:.028,combat?-.48:0,combat?-.12:-.036,0,144,0)
 }
 if(name.startsWith('Arm')||name=='Featherblades'){
 if(name=='Featherblades')side=-1
 if(combat&&side<0){
 if(name=='Featherblades'){
 let i=(z<9?0:z<11?1:2)
 let u=x+42+i*4,v=y-81-i*8,a=.96-i*.19
 return [-77-i*4+1.6*(u*cos(a)-v*sin(a)),123+i*13+1.6*(v*cos(a)+u*sin(a)),41+i*2]
 }
 rot(-.45,.03,-.08,-28,105,0)
 rot(-.59,.07,-1.28,-19,133,0)
 }else if(combat){
 if(['Bracer','Fingerless glove'].includes(part))rot(-1.04,-.23,-.33,28,105,0)
 rot(.58,0,.29,19,133,0)
 }else{
 if(['Bracer','Fingerless glove'].includes(part)||name=='Featherblades')rot(-.19,0,-side*.14,side*28,105,0)
 rot(.09,0,side*.045,side*19,133,0)
 }
 }
 if(name.startsWith('Leg')){
 let f=Math.max(0,1-y/93)
 x+=side*f*(combat?19:2);z-=side*f*(combat?25:3)
 if(combat){z+=Math.sin(f*PI)*9;y-=9*(1-f)}
 }else if(combat){rot(.115,.34,.12,0,96,0);y-=9}
 return [x,y,z]
}
for(let t of tris){
 t.ready=t.pts.map(p=>shape(p,t.name,t.part,true))
 t.pts=t.pts.map(p=>shape(p,t.name,t.part,false))
}
for(let ready of [false,true]){
 let base=ready?'Owl_Cast':'Owl_Featherblade'
 let obj='mtllib OwlPaint.mtl\n',last=''
 tris.forEach(({pts,ready:pose,m,name,tex,e,keys},i)=>{
 if(last!=name){obj+='g '+name.replaceAll(' ','_')+'\nusemtl OwlPaint\n';last=name}
 let vs=ready?pose:pts
 vs.forEach((p,k)=>{e.vertices[keys[k]]=sc(p).map((v,j)=>v-e.origin[j]);obj+='v '+p.map(t=>(t/100).toFixed(5)).join(' ')+'\n'})
 for(let [u,v] of tex)obj+='vt '+u/size+' '+(1-v/size)+'\n'
 obj+='f '+[1,2,3].map(j=>(i*3+j)+'/'+(i*3+j)).join(' ')+'\n'
 })
 fs.writeFileSync(base+'.bbmodel',JSON.stringify({...model,name:base,groups:model.groups.map(g=>({...g,children:[]}))}))
 fs.writeFileSync(base+'.obj',obj)
}
fs.writeFileSync('OwlPaint.mtl','newmtl OwlPaint\nKd 1 1 1\nmap_Kd OwlPaint.png\n')
fs.writeFileSync('OwlPaint.png',atlas);fs.writeFileSync('OwlGlow.png',glow)
console.log(tris.length)
let W=2080,H=820,pix=Buffer.alloc(W*H*3),depth=new Float32Array(W*H).fill(-999)
for(let i=0;i<W*H;i++){let f=Math.floor(i/W)/H;pix.set([40+27*f,39+25*f,58+27*f],i*3)}
for(let [off,t,tilt,sz,cy,action] of [[240,0,0,3.8,94],[556,PI/2,0,3.8,94],[888,-.77,.16,3.8,94],[1230,PI,0,3.8,94],[1830,.46,.12,3.57,94,1]]){
 function map([x,y,z]){
 let h=x*sin(t)+z*cos(t);y-=cy
 return [off+(x*cos(t)-z*sin(t))*sz,420-(y*cos(tilt)-h*sin(tilt))*sz,h*cos(tilt)+y*sin(tilt)]
 }
 for(let {pts,ready,m,tex,name} of tris){if(action)pts=ready
 let [a,b,c]=pts.map(map),[x,y,z]=a,[j,k,l]=b.map((v,i)=>v-a[i]),[p,q,r]=c.map((v,i)=>v-a[i]),D=j*q-k*p
 if(D>=0)continue
 let nx=(k*r-l*q)/sz,ny=(l*p-j*r)/sz,n=-D,L=.68+.41*Math.max(0,(-.35*nx-.65*ny+.72*n)/Math.hypot(nx,ny,n))
 if(name=='Featherblades')L=1.35
 for(let Y=Math.max(0,Math.floor(Math.min(y,b[1],c[1])));Y<=Math.min(H-1,Math.max(y,b[1],c[1]));Y++)
 for(let X=Math.floor(Math.min(x,b[0],c[0]));X<=Math.max(x,b[0],c[0]);X++){
 let u=((X-x)*q-(Y-y)*p)/D,v=((Y-y)*j-(X-x)*k)/D,i=X+Y*W,h=z+u*l+v*r
 if(u>=0&&v>=0&&u+v<=1&&h>depth[i]){let [tx,ty]=tex[0].map((val,k)=>val*(1-u-v)+tex[1][k]*u+tex[2][k]*v);pix.set([...sample(tx,ty)].map(t=>Math.min(255,t*L)),i*3);depth[i]=h}
 }
 }
}
fs.writeFileSync('Preview.png',png(W,H,(x,y)=>pix.subarray((x+y*W)*3,(x+y*W)*3+3)))
{
let W=1570,H=820,pix=Buffer.alloc(W*H*3),depth=new Float32Array(W*H).fill(-999)
for(let i=0;i<W*H;i++){let f=Math.floor(i/W)/H;pix.set([40+27*f,39+25*f,58+27*f],i*3)}
for(let [off,t,tilt,sz,cy,action] of [[308,.27,.12,10.6,155],[1290,.62,.65,3.98,94,1]]){
 function map([x,y,z]){
 let h=x*sin(t)+z*cos(t);y-=cy
 return [off+(x*cos(t)-z*sin(t))*sz,420-(y*cos(tilt)-h*sin(tilt))*sz,h*cos(tilt)+y*sin(tilt)]
 }
 for(let {pts,ready,m,tex,name} of tris){if(action)pts=ready
 let [a,b,c]=pts.map(map),[x,y,z]=a,[j,k,l]=b.map((v,i)=>v-a[i]),[p,q,r]=c.map((v,i)=>v-a[i]),D=j*q-k*p
 if(D>=0)continue
 let nx=(k*r-l*q)/sz,ny=(l*p-j*r)/sz,n=-D,L=.68+.41*Math.max(0,(-.35*nx-.65*ny+.72*n)/Math.hypot(nx,ny,n))
 if(name=='Featherblades')L=1.35
 for(let Y=Math.max(0,Math.floor(Math.min(y,b[1],c[1])));Y<=Math.min(H-1,Math.max(y,b[1],c[1]));Y++)
 for(let X=Math.floor(Math.min(x,b[0],c[0]));X<=Math.max(x,b[0],c[0]);X++){
 let u=((X-x)*q-(Y-y)*p)/D,v=((Y-y)*j-(X-x)*k)/D,i=X+Y*W,h=z+u*l+v*r
 if(u>=0&&v>=0&&u+v<=1&&h>depth[i]){let [tx,ty]=tex[0].map((val,k)=>val*(1-u-v)+tex[1][k]*u+tex[2][k]*v);pix.set([...sample(tx,ty)].map(t=>Math.min(255,t*L)),i*3);depth[i]=h}
 }
 }
}
fs.writeFileSync('Detail.png',png(W,H,(x,y)=>pix.subarray((x+y*W)*3,(x+y*W)*3+3)))
}


