// Pont entre le client PC et le jeu : sauvegarde importée et mods installés par le client.
(function(){
 var C=window.CD_CLIENT;if(!C)return;
 function toast(m,bad){try{var d=document.createElement("div");d.textContent=m;d.style.cssText="position:fixed;left:50%;bottom:24px;transform:translateX(-50%);z-index:99999;max-width:min(720px,92vw);background:#14171f;color:#fff;border:1px solid "+(bad?"#f59e0b":"#ff4655")+";padding:10px 16px;border-radius:10px;font:500 14px/1.4 system-ui,sans-serif;box-shadow:0 8px 24px rgba(0,0,0,.5)";document.body.appendChild(d);setTimeout(function(){d.remove()},7000)}catch(e){}}
 function kinds(d){if(Array.isArray(d)){var f=d[0]||{};return f.nick||f.pseudo?["players"]:["clubs"]}var k=[];if(d&&(d.clubs||d.teams||d.regions))k.push("clubs");if(d&&d.players)k.push("players");return k}
 async function run(){
  try{var R=C.restore;if(R&&R.id&&localStorage.getItem("clutch-division-client-restore")!==R.id){var o=JSON.parse(R.text);if(o&&o.app==="clutch-division"&&o.data){var data={};Object.keys(o.data).forEach(function(k){if(DATA_OK(k)&&typeof o.data[k]==="string")data[k]=o.data[k]});localStorage.setItem("clutch-division-client-restore",R.id);UI.dataPending={data:data,at:o.at,sum:dataSummary(data)};toast("Chargement de la sauvegarde importée par le client…");dataApply();return}}}catch(e){console.warn(e);toast("La sauvegarde importée par le client est illisible.",1)}
  var A={};try{A=JSON.parse(localStorage.getItem("clutch-division-client-mods")||"{}")||{}}catch(e){}
  var done=[],err=[];
  for(var i=0;i<(C.mods||[]).length;i++){var m=C.mods[i];if(A[m.id]===m.h)continue;var ok=false,msg="";
   try{var d=JSON.parse(m.text),K=kinds(d);if(!K.length)msg="ni clubs ni joueurs";
    for(var j=0;j<K.length;j++){var r=m.game==="lr"?lrImport(m.text,K[j]):K[j]==="clubs"?await importClubs(m.text):await importPlayers(m.text);if(r&&r.ok)ok=true;else if(r&&r.msg)msg=r.msg}}catch(e){msg="JSON illisible"}
   if(ok){A[m.id]=m.h;done.push(m.name)}else err.push(m.name+(msg?" ("+msg+")":""))}
  try{localStorage.setItem("clutch-division-client-mods",JSON.stringify(A))}catch(e){}
  // portraits et logos : l'image porte le nom du joueur ou du club (ou son sigle)
  var IA={};try{IA=JSON.parse(localStorage.getItem("clutch-division-client-img")||"{}")||{}}catch(e){}
  var nl=0,np=0,miss=[];
  for(var q=0;q<(C.images||[]).length;q++){var im=C.images[q];if(IA[im.id])continue;var hit=false,k=normK(im.n);
   if(im.k==="logo"){
    try{var blob=await (await fetch(im.d)).blob(),rr=await importLogos([new File([blob],im.n+".png",{type:"image/png"})]);if(rr&&rr.ok)hit=true}catch(e){}
    try{var LP=lrPack(),ch=false;(LP.clubs||[]).forEach(function(c){if(normK(c.name)===k||normK(c.tag)===k){c.logoData=im.d;ch=true}});if(ch){localStorage.setItem(LR_PACK,JSON.stringify(LP));hit=true}}catch(e){}
    if(hit)nl++}
   else{
    try{var VP=getPack(),VI=Object.assign({},IMG),ch2=false;VP.players.forEach(function(p){if(normK(p.nick)===k){VI["ph:"+k]=im.d;p.photo="ph:"+k;ch2=true}});if(ch2&&storePack(VP,VI))hit=true}catch(e){}
    try{var LP2=lrPack(),ch3=false;(LP2.players||[]).forEach(function(p){if(normK(p.nick)===k){p.photo=im.d;ch3=true}});if(ch3){localStorage.setItem(LR_PACK,JSON.stringify(LP2));hit=true}}catch(e){}
    if(hit)np++}
   IA[im.id]=1;if(!hit)miss.push(im.n)}
  try{localStorage.setItem("clutch-division-client-img",JSON.stringify(IA))}catch(e){}
  if(nl||np)done.push((np?np+" portrait"+(np>1?"s":""):"")+(np&&nl?" et ":"")+(nl?nl+" logo"+(nl>1?"s":""):""));
  if(miss.length)err.push("aucun joueur ou club trouvé pour "+miss.slice(0,6).join(", ")+(miss.length>6?"…":"")+" (importe d'abord le patch qui les contient)");
  if(done.length)toast("Installé par le lanceur : "+done.join(", ")+". Ça s'applique aux nouvelles parties.");
  if(err.length)setTimeout(function(){toast("Non installé : "+err.join(" · "),1)},done.length?7200:0);
  try{if(typeof LG!=="undefined"&&LG&&typeof lrRender==="function")lrRender();else if(typeof render==="function")render()}catch(e){}
 }
 window.addEventListener("load",function(){setTimeout(run,400)});
})();
