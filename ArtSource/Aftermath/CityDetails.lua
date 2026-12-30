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
do local s=Sprite(74,54,ColorMode.RGB) local img=Image(74,54,ColorMode.RGB) s.layers[1].name="Wreck"
do local r="//////////////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,0,C[c]) end end end
do local r="//////////////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,1,C[c]) end end end
do local r="//////////////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,2,C[c]) end end end
do local r="/////////////////////////////////////////888//////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,3,C[c]) end end end
do local r="///////////////////////////////////////8877788////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,4,C[c]) end end end
do local r="/////////////////////////////////////88777777788//////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,5,C[c]) end end end
do local r="///////////////////////////////////888777777777788////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,6,C[c]) end end end
do local r="/////////////////////////////////8877777777777777788//////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,7,C[c]) end end end
do local r="///////////////////////////////88777777777777777777788////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,8,C[c]) end end end
do local r="/////////////////////////////8877777772777777777777777887/////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,9,C[c]) end end end
do local r="//////////////////////////888777777777777777777777777777557///////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,10,C[c]) end end end
do local r="/////////////////////////887777777777777777777777777775578////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,11,C[c]) end end end
do local r="///////////////////////887777777777777777777777777777552228///////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,12,C[c]) end end end
do local r="/////////////////////88777777777777777777777777777755222228///////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,13,C[c]) end end end
do local r="/////////////////////8277777777777777777777777777552222222866/////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,14,C[c]) end end end
do local r="////////////////////833327777777777777777777777552222222228666////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,15,C[c]) end end end
do local r="////////////////////83333237777777777777777777552222222222286666//////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,16,C[c]) end end end
do local r="///////////////////28333331337777777777777775522522222222228666666////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,17,C[c]) end end end
do local r="///////////////////8333333133337777777777755222252222222222866666666//////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,18,C[c]) end end end
do local r="///////////////////833333133333337777777552222225222222222228666666666////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,19,C[c]) end end end
do local r="//////////////////883333313333333333777552222222252222222222866666666666//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,20,C[c]) end end end
do local r="//////////////////8333331333333333333552222222222522222222228666666666==//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,21,C[c]) end end end
do local r="/////////////////833333313333333333335222222222225222222222280666666====//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,22,C[c]) end end end
do local r="/////////////////8333333311333333333335222222222252222222200000006======//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,23,C[c]) end end end
do local r="/////////////////8333333331133333333335222222222252222222000040000======//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,24,C[c]) end end end
do local r="////////////////83333333333313333333335222222222252222222004444400======//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,25,C[c]) end end end
do local r="///////////////6883333333333311333333352222222222252222200444244400=====//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,26,C[c]) end end end
do local r="////////////6666668883333333331133333335222222222252222800422222400=====//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,27,C[c]) end end end
do local r="//////////666666666668888333333313333335222222222252288=00422222400===330/" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,28,C[c]) end end end
do local r="////////666666666666666668883333333333335222222222888===00422222400=330///" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,29,C[c]) end end end
do local r="//////666666666666666666666688333333333352222222886=====0044424440030/////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,30,C[c]) end end end
do local r="////666666666666666666666666668883333333522222886========0044444000///////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,31,C[c]) end end end
do local r="//666666666666666666666666666666688883335222288==========000040000////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,32,C[c]) end end end
do local r="//=366666666666666666666666666666666688835288=============0000000/////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,33,C[c]) end end end
do local r="//====6666666666666666666666666666666666858==============33000////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,34,C[c]) end end end
do local r="//=======66666666666666666666666666666663==============33000//////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,35,C[c]) end end end
do local r="//==:>=====666666666666666666666066666===============33000////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,36,C[c]) end end end
do local r="//====:>=====66666666666666660000000===============33000//////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,37,C[c]) end end end
do local r="//======::=====6666666666666000040000============33000////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,38,C[c]) end end end
do local r="//=========<<=<==66666666666004444400=========333000//////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,39,C[c]) end end end
do local r="//===>=<<==<===::<==666666600444244400======330000////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,40,C[c]) end end end
do local r="//311===========<<:===6666600422222400====3300000/////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,41,C[c]) end end end
do local r="////3111=>><==>====::======00422222400==3300000///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,42,C[c]) end end end
do local r="///////31===>>====>3>======004222224003300000/////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,43,C[c]) end end end
do local r="/////////111====>=>><======0044424440000000///////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,44,C[c]) end end end
do local r="///////////0111=============0044444000000/////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,45,C[c]) end end end
do local r="/////////////03111==========00004000000///////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,46,C[c]) end end end
do local r="//////////////00031==========00000000/////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,47,C[c]) end end end
do local r="////////////////000111=====33000000///////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,48,C[c]) end end end
do local r="//////////////////0000113330000000////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,49,C[c]) end end end
do local r="////////////////////000000000000//////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,50,C[c]) end end end
do local r="/////////////////////0/0000000////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,51,C[c]) end end end
do local r="///////////////////////00000//////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,52,C[c]) end end end
do local r="//////////////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,53,C[c]) end end end
s:newCel(s.layers[1],1,img) s:saveAs("Wreck.aseprite") s:saveCopyAs("Wreck.png") s:close() end
do local s=Sprite(42,72,ColorMode.RGB) local img=Image(42,72,ColorMode.RGB) s.layers[1].name="Lamp"
do local r="//////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,0,C[c]) end end end
do local r="//////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,1,C[c]) end end end
do local r="//////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,2,C[c]) end end end
do local r="//////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,3,C[c]) end end end
do local r="//////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,4,C[c]) end end end
do local r="//////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,5,C[c]) end end end
do local r="/////////////////888888888888888//////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,6,C[c]) end end end
do local r="////////////////81111111111111118/////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,7,C[c]) end end end
do local r="///////////////81///////////////18////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,8,C[c]) end end end
do local r="//////////////811///////////333333333333//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,9,C[c]) end end end
do local r="///////////71181////////////333333333333//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,10,C[c]) end end end
do local r="///////////7881/////////////333333333333//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,11,C[c]) end end end
do local r="///////////7811/////////////3AAAAAAAAAA3//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,12,C[c]) end end end
do local r="///////////811///////////////AABBBBBBAA///" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,13,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,14,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,15,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,16,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,17,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,18,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,19,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,20,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,21,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,22,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,23,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,24,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,25,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,26,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,27,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,28,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,29,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,30,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,31,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,32,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,33,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,34,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,35,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,36,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,37,C[c]) end end end
do local r="//////////>>>>>///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,38,C[c]) end end end
do local r="//////////>>>>>///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,39,C[c]) end end end
do local r="//////////>>>>>///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,40,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,41,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,42,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,43,C[c]) end end end
do local r="//////////>>>>>///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,44,C[c]) end end end
do local r="//////////>>>>>///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,45,C[c]) end end end
do local r="//////////>>>>>///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,46,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,47,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,48,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,49,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,50,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,51,C[c]) end end end
do local r="///////////711////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,52,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,53,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,54,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,55,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,56,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,57,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,58,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,59,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,60,C[c]) end end end
do local r="/////////227112///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,61,C[c]) end end end
do local r="/////////227222///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,62,C[c]) end end end
do local r="/////////222222///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,63,C[c]) end end end
do local r="/////////222222///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,64,C[c]) end end end
do local r="/////////222222///////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,65,C[c]) end end end
do local r="/////111122222211111//////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,66,C[c]) end end end
do local r="////11111222222111111/////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,67,C[c]) end end end
do local r="///1111112222221111111////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,68,C[c]) end end end
do local r="////11111111111111111/////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,69,C[c]) end end end
do local r="/////111111111111111//////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,70,C[c]) end end end
do local r="////////////1/////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,71,C[c]) end end end
s:newCel(s.layers[1],1,img) s:saveAs("Lamp.aseprite") s:saveCopyAs("Lamp.png") s:close() end
do local s=Sprite(66,56,ColorMode.RGB) local img=Image(66,56,ColorMode.RGB) s.layers[1].name="Fence"
do local r="////////////////////////////////////////////////////////////133355" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,0,C[c]) end end end
do local r="//////////////////////////////////////////////////////////33135555" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,1,C[c]) end end end
do local r="////////////////////////////////////////////////////////3333155555" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,2,C[c]) end end end
do local r="//////////////////////////////////////////////////////333355155555" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,3,C[c]) end end end
do local r="////////////////////////////////////////////////////33335555155555" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,4,C[c]) end end end
do local r="//////////////////////////////////////////////////3333555555155577" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,5,C[c]) end end end
do local r="////////////////////////////////////////////////333355555555157777" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,6,C[c]) end end end
do local r="/////////////////////////////////////////////133335555555555177744" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,7,C[c]) end end end
do local r="////////////////////////////////////////////3133555555555577174444" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,8,C[c]) end end end
do local r="//////////////////////////////////////////333155555555557777144444" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,9,C[c]) end end end
do local r="////////////////////////////////////////33335155555555777744144444" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,10,C[c]) end end end
do local r="//////////////////////////////////////3333555155555577774444144444" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,11,C[c]) end end end
do local r="////////////////////////////////////333355555155557777444444144444" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,12,C[c]) end end end
do local r="//////////////////////////////////33335555555155777744444444144444" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,13,C[c]) end end end
do local r="//////////////////////////////113333555555555177774444444444144444" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,14,C[c]) end end end
do local r="//////////////////////////////133355555555557177444444444444144477" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,15,C[c]) end end end
do local r="////////////////////////////33135555555555777144444444444444147777" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,16,C[c]) end end end
do local r="//////////////////////////3333155555555577774144444444444444177722" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,17,C[c]) end end end
do local r="////////////////////////3333551555555577774441444444444444771722//" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,18,C[c]) end end end
do local r="//////////////////////3333555515555577774444414444444444777712////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,19,C[c]) end end end
do local r="////////////////////333355555515557777444444414444444477772211////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,20,C[c]) end end end
do local r="//////////////////3333555555551577774444444441444444777722//11////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,21,C[c]) end end end
do local r="///////////////13333555555555517774444444444414444777722//////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,22,C[c]) end end end
do local r="//////////////3133555555555577174444444444444144777722////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,23,C[c]) end end end
do local r="////////////3331555555555577771444444444444441777722//////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,24,C[c]) end end end
do local r="//////////3333515555555577774414444444444444717722////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,25,C[c]) end end end
do local r="////////3333555155555577774444144444444444777122//////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,26,C[c]) end end end
do local r="//////33335555515555777744444414444444447777211///////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,27,C[c]) end end end
do local r="////3333555555515577774444444414444444777722/11///////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,28,C[c]) end end end
do local r="113333555555555177774444444444144444777722///11///////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,29,C[c]) end end end
do local r="1333555555555571774444444444441444777722//////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,30,C[c]) end end end
do local r="13555555555577714444444444444414777722////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,31,C[c]) end end end
do local r="155555555577774144444444444444177722//////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,32,C[c]) end end end
do local r="1555555577774441444444444444771722////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,33,C[c]) end end end
do local r="15555577774444414444444444777712//////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,34,C[c]) end end end
do local r="15557777444444414444444477772211//////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,35,C[c]) end end end
do local r="1577774444444441444444777722//11//////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,36,C[c]) end end end
do local r="17774444444444414444777722////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,37,C[c]) end end end
do local r="174444444444444144777722//////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,38,C[c]) end end end
do local r="1444444444444441777722////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,39,C[c]) end end end
do local r="14444444444444717722//////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,40,C[c]) end end end
do local r="144444444444777122////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,41,C[c]) end end end
do local r="14444444447777211/////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,42,C[c]) end end end
do local r="14444444777722/11/////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,43,C[c]) end end end
do local r="144444777722///11/////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,44,C[c]) end end end
do local r="1444777722////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,45,C[c]) end end end
do local r="14777722//////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,46,C[c]) end end end
do local r="177722////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,47,C[c]) end end end
do local r="1722//////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,48,C[c]) end end end
do local r="12////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,49,C[c]) end end end
do local r="11////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,50,C[c]) end end end
do local r="11////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,51,C[c]) end end end
do local r="//////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,52,C[c]) end end end
do local r="//////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,53,C[c]) end end end
do local r="//////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,54,C[c]) end end end
do local r="//////////////////////////////////////////////////////////////////" for i=1,#r do local c=r:byte(i)-48 if c>=0 then img:drawPixel(i-1,55,C[c]) end end end
s:newCel(s.layers[1],1,img) s:saveAs("Fence.aseprite") s:saveCopyAs("Fence.png") s:close() end
