const fs=require('fs'),bb=JSON.parse(fs.readFileSync('ArtSource/Owl3D/Refined/Owl_Featherblade.bbmodel'))
let obj='o OwlIce\n',count=0
for(const e of bb.elements){
 if(['Expression','Belts','Field kit','Chevron','Owl insignia','Rose quills'].includes(e.name))continue
 for(const f of Object.values(e.faces)){
 let uv=f.uv[f.vertices[0]],cell=Math.floor(uv[0]/160)+6*Math.floor(uv[1]/160)
 if([17,18,19,20,24,25,26].includes(cell)&&e.name!='Tie'&&!(cell==17&&e.name=='Laced boots'))continue
 for(const key of f.vertices)obj+='v '+e.vertices[key].map((x,i)=>((x+e.origin[i])/16).toFixed(6)).join(' ')+'\n'
 obj+='f '+[1,2,3].map(i=>count+i).join(' ')+'\n'
 count+=3
 }}
fs.writeFileSync('Assets/Capital3D/Resources/OwlIce.obj',obj);console.log(count/3)
