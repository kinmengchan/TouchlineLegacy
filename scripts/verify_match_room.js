// Local smoke test for clip boundaries and playback controls without a browser.
// Real media decoding and audio playback require separate checks.
const assert=require('node:assert/strict'),vm=require('node:vm'),fs=require('node:fs');
class Element {
 constructor(){this.children=[];this.currentTime=0;this.value=0}
 setAttribute(k,v){this[k]=v}
 append(b){this.children.push(b)}
 querySelector(){return otherVideo}
 play(){return Promise.resolve()}
 pause(){}
}
const otherVideo=new Element(), elements={}, document={querySelector:s=>elements[s]??=new Element(),createElement:()=>new Element()};
let next;
vm.runInNewContext(fs.readFileSync('docs/ME65.html','utf8').split('<script>')[1].split('</script>')[0],{document,Audio:Element,requestAnimationFrame:f=>{next=f},cancelAnimationFrame(){}});
const video=elements.video, buttons=elements.nav.children;
assert.equal(buttons.length,17);
buttons.forEach((b,i)=>{
 b.onclick();assert.equal(Math.floor(video.currentTime*15),i*39);
 elements['#next'].onclick();assert.equal(Math.floor(video.currentTime*15),i*39+1);
 elements['#prev'].onclick();assert.equal(Math.floor(video.currentTime*15),i*39);
 elements['#speed'].onclick();assert.equal(video.playbackRate,i===14?2:4);
 elements['#speed'].onclick();assert.equal(video.playbackRate,1);
 elements['#play'].onclick();video.currentTime=(i+1)*39/15;next();
 assert.equal(Math.floor(video.currentTime*15),i*39)
});
elements['#compare'].onclick();
for(let i=0;i<39;i++){
 elements.input.value=i;elements.input.oninput();
 assert.equal(Math.floor(video.currentTime*15),2*39+i);assert.equal(Math.floor(otherVideo.currentTime*15),3*39+i)
}
console.log('17 selections, loops, speed controls, stepping and 39 comparison positions passed')
