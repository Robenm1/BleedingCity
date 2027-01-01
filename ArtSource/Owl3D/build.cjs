const fs=require('fs'),z=require('zlib'),id=require('crypto').randomUUID;
const {sin,cos,PI}=Math, pal='171424 292338 403651 57465c 948698 c6bfd7 f4ecfa ffc6a6 d78f80 242942 363963 52578e 727eb6 52547b 8189b9 abb6e5 dbe3ff 740c46 d51a76 ff53ac ffa5ed 5098dd 96edff 16182a 372737 674455 ccc4cc fff5f4'.split(' ').map(h=>Buffer.from(h,'hex'))
function png(w,h,fn){
 const int=n=>{let b=Buffer.alloc(4);b.writeUInt32BE(n);return b}
 const chunk=(s,b)=>{let t=Buffer.concat([Buffer.from(s),b]);return Buffer.concat([int(b.length),t,int(z.crc32(t))])}
 let data=Buffer.alloc((3*w+1)*h)
 for(let y=0;y<h;y++)for(let x=0;x<w;x++)data.set(fn(x,y),y*(3*w+1)+1+3*x)
 return Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',Buffer.concat([int(w),int(h),Buffer.from([8,2,0,0,0])])),chunk('IDAT',z.deflateSync(data)),chunk('IEND',Buffer.alloc(0))])
}
let atlas=png(64,32,(x,y)=>pal[(x>>3)+8*(y>>3)]||pal[0])
let model={meta:{format_version:'5.0',model_format:'free',box_uv:false},name:'Owl',resolution:{width:64,height:32},outliner:[],groups:[],elements:[],textures:[{name:'Owl.png',uuid:id(),id:'0',width:64,height:32,uv_width:64,uv_height:32,internal:true,source:'data:image/png;base64,'+atlas.toString('base64')}]}
let tris=[],g,e,sc=a=>a.map(v=>+(v*.16).toFixed(5))
function group(name,x,y,z=0){g={name,origin:sc([x,y,z]),uuid:id(),children:[]};model.groups.push(g);model.outliner.push({uuid:g.uuid,children:g.children})}
function part(name){e={name,uuid:id(),type:'mesh',origin:g.origin,vertices:{},faces:{}};g.children.push(e.uuid);model.elements.push(e)}
function tri(a,b,c,m){
 let pts=[a,b,c],u=8*(m%8)+4,v=8*(m>>3)+4,uv={},keys=pts.map((p,i)=>{
 let k=p.key??=(Object.keys(e.vertices).length).toString(36).padStart(4,'0')
 e.vertices[k]=sc(p).map((v,j)=>v-e.origin[j]);uv[k]=[u+[-2,2,0][i],v+[-2,-2,2][i]];return k})
 e.faces[Object.keys(e.faces).length.toString(36).padStart(4,'0')]={vertices:keys,uv,texture:0};tris.push({pts,m,name:g.name})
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
function fur(x,y,z,r,i){loft(i%3?6:5,[[y-r*1.35,x+.25*r*sin(i),z+.2*r,.2],[y-r*.25,x,z,r],[y+r*.6,x,z,.88*r],[y+r,x,z,.38*r]],5)}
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
let waist=panel(99,18,16,.47,11),chest=panel(127,23,17,.4,11);panel(138,22,14,.32,11)
for(let k of [0,14]){
 line(hem[k],waist[k],1.3,5);line(waist[k],chest[k],1.25,5)
}
part('Field kit')
patch(0,99,15,4,2.8,26);patch(0,99,15.2,2.8,1.8,24);patch(1,99,15.4,1.7,.45,5)
loft(24,[[96,0,-2,19.5,17],[102,0,-2,19,17]],12)
for(let s of [-1,1]){
 loft(25,[[91,s*12,-16,5.3,3],[101,s*12,-16,5.5,3]],6)
 loft(24,[[96,s*12,-16,5.8,3.7],[101,s*12,-16,5.8,3.7]],6)
 line([s*12,98,-19.5],[s*12,95,-19.5],1,4)
 line([s*13,96,11],[s*19,67,16],1,17)
 line([s*14,94,11],[s*15,88,12],.8,19)
 line([s*11,105,14],[s*9,124,14],.65,18)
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
 loft(1,[[15,x*1.25,0,4.7],[36,x*1.15,-1,6.1],[51,x,1,5.6],[75,x,0,7.8,8.6]])
 loft(24,[[69,x,0,8.2,9],[74,x,0,8.3,9]])
 patch(x,71,8.7,1.4,2.3,4)
 part('Laced boots')
 x*=1.24
 for(let [a,b,m,w] of [[0,2.5,17,7.3],[2.5,4,5,7.4],[4,9,1,7.2]])loft(m,[[a,x,4,w,12],[b,x,4,w,12]])
 loft(1,[[8,x,4,7,12],[14,x,1,6,8],[23,x,0,6,6]])
 for(let j=0;j<3;j++)for(let q of [-1,1])line([x+q*3,11+j*3,12-j*1.8],[x-q*3,14+j*3,10-j*1.8],.59,18)
 for(let i=0;i<8;i++)fur(x+5*sin(i*.785),23,5*cos(i*.785),3,i)
 group('Arm '+side,s*19,133);part('Parka sleeve')
 loft(11,[[104,s*28,0,7],[109,s*28,0,10],[117,s*25,0,8],[130,s*21,0,8.8],[136,s*18,0,5]])
 loft(10,[[103,s*28,0,8],[108,s*28,0,10]])
 loft(1,[[87,s*31,2,4],[105,s*28,0,5]])
 for(let i=0;i<8;i++)fur(s*30+5*sin(i*.785),96,1+5*cos(i*.785),3.1,i)
 part('Fingerless glove')
 loft(0,[[80,s*32,3,3,4],[86,s*32,2,4,5],[92,s*30,1,3.8]])
 for(let i=0;i<3;i++)line([s*32,81,i*2.5],[s*31,78+i*.45,i*2.5],1.15,7)
 line([s*30,86,5],[s*29,81,7],1.6,1)
 line([s*25,125,8],[s*25,117,8],1,6);line([s*21,125,8],[s*25,121,8],1,6);line([s*29,125,8],[s*25,121,8],1,6)
}
group('Head',0,144);part('Face')
loft(7,[[143,0,4,3.8,5],[147,0,2,9,9.5],[154,0,1,13,12],[164,0,1,13,12],[172,0,0,10,9]],10)
part('Expression')
for(let s of [-1,1]){
 let x=5*s
 patch(x,156,12.65,3.4,1.7,27);patch(x,156,12.85,1.9,1.85,9)
 patch(x,155.65,13,1.42,1.2,21);patch(x-.55,156.4,13.2,.55,.55,27)
 line([s*1.6,157.5,13.3],[s*9,158.4,13.3],.65,0)
 line([s*2,160,12.8],[s*8,161.8,12.8],.59,13)
 let frame=[[1,157.9,14],[10.8,159,12.1],[9.4,153.6,12.5],[2.5,153,14]].map(([x,y,z])=>[s*x,y,z])
 frame.forEach((v,i)=>line(v,frame[(i+1)%4],.63,17))
 line(frame[1],[s*13,158,1],.54,17)
}
line([-2,157,14],[2,157,14],.55,17)
tri([-1.2,151.8,12],[1.2,151.8,12],[0,155,13.4],8)
line([-2,148.6,11.9],[2,148.6,11.9],.36,25)
part('Silver bob')
loft(13,[[143,0,-5,9,6],[150,0,-5,14,9],[163,0,-3,15,12],[172,0,-1,13,12],[177,0,0,7,7],[178,0,0,2,2]],10)
for(let s of [-1,1]){
 loft(14,[[141,s*10,3,.18],[149,s*13,5,3.5,5],[162,s*12,4,4.5,7],[171,s*8,4,6,7],[176,s*4,2,4,5]],6)
 loft(15,[[s<0?151:157,s*13,12,.1],[162,s*9,11,4.6,3.5],[169,s*5.8,10,6.6,4.7],[175,s*4,6,5.6,5],[178,s*2,2,.8]],7)
 loft(16,[[162,s*11,14,.1],[170,s*6,14,1.7,.85],[175,s*3,11,.2]],5)
}
line([8,162,15],[12,168,12],1.45,17);line([8,162,16],[12,168,13],.6,19)
part('Nape layers')
for(let i=-2;i<=2;i++){
 let x=i*5
 loft(i%2?13:14,[[143+Math.abs(i)*2,x*.81,-13+Math.abs(i),.18],[156,x,-16+Math.abs(i)*1.5,4,3],[168,x*.94,-14+Math.abs(i),4,3],[176,x*.46,-7,2,2]],5)
}
group('Ponytail',7,173,-8);part('Tie')
loft(17,[[170,7,-8,5],[177,9,-10,5]])
part('Swept plumes')
for(let i=0;i<4;i++){
 let x=26+i*2,z=-7-i*4
 loft([15,14,13,14][i],[[149+i*4,x-2,z-3,.12],[161+i*3,x+1,z,3.6,3],[174+i*2,x-3,z,6,4.6],[181+i,x-9,z,7,5],[185+i,x-11,z,2,2]],6)
}
loft(15,[[172,8,-9,3],[179,12,-10,7,7],[184,16,-11,7,7],[187,19,-12,4,4]],7)
group('Featherblades',-31,84,6);part('Rose quills')
for(let i=0;i<3;i++){
 let x=-42-i*4,y=81+i*6,z=8+i*2,dx=6-i*1.6,dy=3+i*2.7
 line([x+dx,y-dy,z],[x-dx,y+dy,z],.41,20)
 for(let s of [-1,1]){
 for(let j=-1;j<2;j++){
 let f=j*.34
 line([x+dx*f,y-dy*f,z+.1],[x+dx*(f+.22)+s*dy*.22,y-dy*(f+.22)+s*dx*.22,z],.22,20)
 }
 let a=[x+dx,y-dy,z],b=[x+dy*.3*s,y+dx*.3*s,z-1],c=[x-dx,y+dy,z],d=[x,y,z]
 for(let p of [[a,b,d],[d,b,c]]){tri(...p,s==1?18:19);tri(...p.reverse(),s==1?18:19)}
 }
}
fs.writeFileSync('Owl_Featherblade.bbmodel',JSON.stringify({...model,groups:model.groups.map(g=>({...g,children:[]}))}))
fs.writeFileSync('Owl.png',atlas)
let obj='mtllib Owl.mtl\n',last=''
tris.forEach(({pts,m,name},i)=>{
 if(last!=name){obj+='g '+name.replaceAll(' ','_')+'\nusemtl Owl\n';last=name}
 for(let p of pts)obj+='v '+p.map(t=>(t/100).toFixed(5)).join(' ')+'\n'
 obj+='vt '+((m%8+.5)/8)+' '+(1-((m>>3)+.5)/4)+'\n'
 obj+='f '+[1,2,3].map(j=>(i*3+j)+'/'+(i+1)).join(' ')+'\n'
})
fs.writeFileSync('Owl.obj',obj);fs.writeFileSync('Owl.mtl','newmtl Owl\nKd 1 1 1\nmap_Kd Owl.png\n')
console.log(tris.length)

let W=1320,H=830,pix=Buffer.alloc(W*H*3),depth=new Float32Array(W*H).fill(-999)
for(let i=0;i<W*H;i++)pix.set([32,31,45],i*3)
for(let [off,t,tilt,sz,cy] of [[246,0,0,4,94],[690,-.65,.16,4,94],[1080,PI+.44,.09,3.8,94]]){
 function map([x,y,z]){
 let h=x*sin(t)+z*cos(t);y-=cy
 return [off+(x*cos(t)-z*sin(t))*sz,420-(y*cos(tilt)-h*sin(tilt))*sz,h*cos(tilt)+y*sin(tilt)]
 }
 for(let {pts,m} of tris){
 let [a,b,c]=pts.map(map),[x,y,z]=a,[j,k,l]=b.map((v,i)=>v-a[i]),[p,q,r]=c.map((v,i)=>v-a[i]),D=j*q-k*p
 if(D>=0)continue
 let nx=(k*r-l*q)/sz,ny=(l*p-j*r)/sz,n=-D,L=.68+.41*Math.max(0,(-.35*nx-.65*ny+.72*n)/Math.hypot(nx,ny,n))
 let col=[...pal[m]].map(v=>Math.min(255,Math.round(v*L)))
 for(let Y=Math.max(0,Math.floor(Math.min(y,b[1],c[1])));Y<=Math.min(H-1,Math.max(y,b[1],c[1]));Y++)
 for(let X=Math.floor(Math.min(x,b[0],c[0]));X<=Math.max(x,b[0],c[0]);X++){
 let u=((X-x)*q-(Y-y)*p)/D,v=((Y-y)*j-(X-x)*k)/D,i=X+Y*W,h=z+u*l+v*r
 if(u>=0&&v>=0&&u+v<=1&&h>depth[i]){pix.set(col,i*3);depth[i]=h}
 }
 }
}
fs.writeFileSync('Preview.png',png(W,H,(x,y)=>pix.subarray((x+y*W)*3,(x+y*W)*3+3)))
