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
  if(done.length)toast("Mods installés par le client : "+done.join(", ")+". Ils s'appliquent aux nouvelles parties.");
  if(err.length)setTimeout(function(){toast("Mods non installés : "+err.join(", "),1)},done.length?7200:0);
  try{if(typeof LG!=="undefined"&&LG&&typeof lrRender==="function")lrRender();else if(typeof render==="function")render()}catch(e){}
 }
 window.addEventListener("load",function(){setTimeout(run,400)});
})();
