/**
 * Shared in-WebView toast notification system.
 *
 * Usage in React Native:
 *   webviewRef.current?.injectJavaScript(`showToast('success','Title','Message'); true;`);
 *
 * Types: 'success' | 'error' | 'warning' | 'info'
 */

export const TOAST_CSS = `
  #toast-container{
    position:fixed;top:12px;left:12px;right:12px;
    z-index:99999;display:flex;flex-direction:column;gap:8px;pointer-events:none;
  }
  .tms-toast{
    display:flex;align-items:flex-start;gap:10px;
    padding:13px 14px 13px 14px;border-radius:14px;
    background:#fff;
    box-shadow:0 8px 30px rgba(0,0,0,0.13),0 2px 8px rgba(0,0,0,0.07);
    border-left:4px solid #ccc;
    pointer-events:all;position:relative;overflow:hidden;
    transform:translateY(-120%);opacity:0;
    transition:transform 0.38s cubic-bezier(0.175,0.885,0.32,1.275),opacity 0.3s ease;
  }
  .tms-toast.tms-show{transform:translateY(0);opacity:1;}
  .tms-toast.tms-hide{transform:translateY(-120%);opacity:0;}
  .tms-toast.tms-success{border-color:#16A085;}
  .tms-toast.tms-error  {border-color:#E53E3E;}
  .tms-toast.tms-warning{border-color:#F59E0B;}
  .tms-toast.tms-info   {border-color:#3B82F6;}
  .tms-toast-icon{font-size:22px;flex-shrink:0;margin-top:1px;}
  .tms-success .tms-toast-icon{color:#16A085;}
  .tms-error   .tms-toast-icon{color:#E53E3E;}
  .tms-warning .tms-toast-icon{color:#F59E0B;}
  .tms-info    .tms-toast-icon{color:#3B82F6;}
  .tms-toast-title{font-weight:700;font-size:13px;color:#1a202c;line-height:1.3;}
  .tms-toast-msg{font-size:11px;color:#718096;margin-top:2px;line-height:1.4;}
  .tms-toast-close{margin-left:auto;color:#cbd5e0;font-size:16px;padding:0 0 0 4px;cursor:pointer;flex-shrink:0;line-height:1;}
  .tms-toast-bar{
    position:absolute;bottom:0;left:0;height:3px;width:100%;
    transform-origin:left;animation:tmsBar linear forwards;
  }
  .tms-success .tms-toast-bar{background:#16A085;}
  .tms-error   .tms-toast-bar{background:#E53E3E;}
  .tms-warning .tms-toast-bar{background:#F59E0B;}
  .tms-info    .tms-toast-bar{background:#3B82F6;}
  @keyframes tmsBar{from{transform:scaleX(1);}to{transform:scaleX(0);}}
`;

export const TOAST_JS = `
(function(){
  if(window._tmsToastReady) return;
  window._tmsToastReady = true;

  function ensureContainer(){
    var c = document.getElementById('toast-container');
    if(!c){ c=document.createElement('div'); c.id='toast-container'; document.body.appendChild(c); }
    return c;
  }

  var ICONS = { success:'check_circle', error:'error_outline', warning:'warning_amber', info:'info' };

  window.showToast = function(type, title, message, duration){
    duration = duration || 3200;
    var icon = ICONS[type] || 'info';
    var el = document.createElement('div');
    el.className = 'tms-toast tms-'+type;
    el.innerHTML =
      '<span class="material-symbols-outlined tms-toast-icon">'+icon+'</span>'+
      '<div style="flex:1;min-width:0">'+
        '<p class="tms-toast-title">'+title+'</p>'+
        (message ? '<p class="tms-toast-msg">'+message+'</p>' : '')+
      '</div>'+
      '<span class="material-symbols-outlined tms-toast-close" onclick="this.closest(\'.tms-toast\').remove()">close</span>'+
      '<div class="tms-toast-bar" style="animation-duration:'+duration+'ms"></div>';

    ensureContainer().appendChild(el);
    // trigger enter animation
    requestAnimationFrame(function(){ requestAnimationFrame(function(){ el.classList.add('tms-show'); }); });

    // auto-dismiss
    setTimeout(function(){
      el.classList.remove('tms-show');
      el.classList.add('tms-hide');
      setTimeout(function(){ if(el.parentNode) el.parentNode.removeChild(el); }, 380);
    }, duration);
  };
})();
`;

/** Helper: build the injectJavaScript string to show a toast from React Native */
export function buildShowToast(
    type: 'success' | 'error' | 'warning' | 'info',
    title: string,
    message = '',
    duration = 3200,
): string {
    const t = title.replace(/'/g, "\\'");
    const m = message.replace(/'/g, "\\'");
    return `showToast('${type}','${t}','${m}',${duration}); true;`;
}
