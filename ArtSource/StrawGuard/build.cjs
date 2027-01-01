const fs=require('fs'),z=require('zlib'),id=require('crypto').randomUUID;
const {sin,cos,PI}=Math, pal='201820 38232a 502d24 733d25 9e5930 b57a4c e7b373 633332 787547 9c944e b8ae59 d9ce72 f6e5a0 585462 847f8c aaa5b1 d8d5d7 661e2a a83035 d55344 ef8962 221921 433031 837471 9c7755 c6a368 5c4b38 30242b'.split(' ').map(h=>Buffer.from(h,'hex'))
function png(w,h,fn){
 const int=n=>{let b=Buffer.alloc(4);b.writeUInt32BE(n);return b}
 const chunk=(s,b)=>{let t=Buffer.concat([Buffer.from(s),b]);return Buffer.concat([int(b.length),t,int(z.crc32(t))])}
 let data=Buffer.alloc((3*w+1)*h)
 for(let y=0;y<h;y++)for(let x=0;x<w;x++)data.set(fn(x,y),y*(3*w+1)+1+3*x)
 return Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',Buffer.concat([int(w),int(h),Buffer.from([8,2,0,0,0])])),chunk('IDAT',z.deflateSync(data)),chunk('IEND',Buffer.alloc(0))])
}
let atlas=png(64,32,(x,y)=>pal[(x>>3)+8*(y>>3)]||pal[0])
let model={meta:{format_version:'5.0',model_format:'free',box_uv:false},name:'StrawGuard',resolution:{width:64,height:32},outliner:[],groups:[],elements:[],textures:[{name:'StrawGuard.png',uuid:id(),id:'0',width:64,height:32,uv_width:64,uv_height:32,internal:true,source:'data:image/png;base64,'+atlas.toString('base64')}]}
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
group('Oak stand',0,0);part('Octagonal foot')
loft(3,[[0,0,0,50,42],[8,0,0,50,42],[16,0,0,40,34]],8)
loft(2,[[14,0,0,36,31],[20,0,0,31,26]],8)
loft(4,[[12,0,0,14],[175,0,0,11]],7)
for(let i=0;i<4;i++){let x=sin(i*PI/2),z=cos(i*PI/2);line([31*x,12,31*z],[9*x,42,9*z],7,3)}
for(let y of [42,47,52,157,162])loft(24,[[y,0,0,14],[y+4,0,0,14]],9)
group('Sack',0,73);part('Padded tunic')
loft(3,[[62,0,0,31,18],[76,0,0,33,20]],10)
loft(11,[[69,0,0,34,21],[80,0,0,42,24],[109,0,0,36,25],[133,0,0,49,26],[148,0,0,41,20],[155,0,0,18,15]],10)
loft(9,[[68,0,0,35,22],[72,0,0,39,23]],10)
loft(2,[[146,0,0,25,20],[157,0,0,18,16]],9)
for(let s of [-1,1]){
 loft(10,[[117,46*s,0,13,14],[127,52*s,0,17,19],[146,48*s,0,18,19],[151,40*s,0,12,15]],7)
 line([51*s,133,0],[80*s,133,0],14,4)
 line([66*s,133,0],[71*s,133,0],15,2)
 line([80*s,133,0],[80.5*s,133,0],14,5)
 loft(4,[[123,78*s,0,6,8],[133,78*s,0,10,14],[143,78*s,0,6,8]],6)
 for(let y=81;y<125;y+=7)line([s*28,y,19],[s*33,y+2,18],1.2,8)
 for(let i=0;i<4;i++)line([s*(22+5*i),144-i,19],[s*(26+5*i),141-i,20],1,12)
}
part('Target')
function disc(y,r,z,m,n=16){let p=i=>[r*cos(i*2*PI/n),y+r*sin(i*2*PI/n),z];for(let i=0;i<n;i++)tri([0,y,z],p(i),p(i+1),m)}
for(let [r,z,m] of [[25,25,8],[23,25.5,18],[17,26,12],[10,26.5,18],[5,27,19]])disc(108,r,z,m)
for(let i=0;i<8;i++){let t=i*PI/4;line([24*cos(t),108+24*sin(t),26],[27*cos(t),108+27*sin(t),25],.85,3)}
group('Mask',0,158);part('Iron face')
loft(14,[[155,0,2,11,10],[164,0,1,20,16],[184,0,0,23,19],[196,0,0,17,15],[200,0,0,8,7]],9)
for(let s of [-1,1]){
 loft(18,[[183,17*s,0,6],[190,26*s,0,6],[197,33*s,1,4],[207,36*s,4,.35]],5)
 loft(17,[[183,17*s,0,6.6],[187,22*s,0,6.7]],5)
 line([s*3,179,19],[s*17,185,15],3.1,0)
 line([s*4,179,22],[s*12,182,20],1.25,19)
 line([s*2,184,19],[s*17,190,13],2.2,16)
 line([s*15,171,14],[s*5,165,18],1.6,1)
 for(let j=0;j<3;j++)line([s*(5+4*j),163+2*j,19-j],[s*(6+4*j),168+2*j,19-j],.78,2)
}
tri([-3,173,19],[3,173,19],[0,182,22],13)
line([-6,165,18],[6,165,18],1.5,1)
line([0,198,9],[0,187,17],1,16)
fs.writeFileSync('StrawGuard.bbmodel',JSON.stringify({...model,groups:model.groups.map(g=>({...g,children:[]}))}))
fs.writeFileSync('StrawGuard.png',atlas)
let obj='mtllib StrawGuard.mtl\n',last=''
tris.forEach(({pts,m,name},i)=>{
 if(last!=name){obj+='g '+name.replaceAll(' ','_')+'\nusemtl StrawGuard\n';last=name}
 for(let p of pts)obj+='v '+p.map(t=>(t/100).toFixed(5)).join(' ')+'\n'
 obj+='vt '+((m%8+.5)/8)+' '+(1-((m>>3)+.5)/4)+'\n'
 obj+='f '+[1,2,3].map(j=>(i*3+j)+'/'+(i+1)).join(' ')+'\n'
})
fs.writeFileSync('StrawGuard.obj',obj);fs.writeFileSync('StrawGuard.mtl','newmtl StrawGuard\nKd 1 1 1\nmap_Kd StrawGuard.png\n')
console.log(tris.length)
let W=960,H=480,pix=Buffer.alloc(W*H*3),depth=new Float32Array(W*H).fill(-999)
for(let i=0;i<W*H;i++)pix.set([32,31,45],i*3)
for(let [off,t,tilt,sz,cy] of [[178,0,0,2,102],[510,-.73,.46,2,102],[800,PI+.44,.15,1.8,102]]){
 function map([x,y,z]){
 let h=x*sin(t)+z*cos(t);y-=cy
 return [off+(x*cos(t)-z*sin(t))*sz,240-(y*cos(tilt)-h*sin(tilt))*sz,h*cos(tilt)+y*sin(tilt)]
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
