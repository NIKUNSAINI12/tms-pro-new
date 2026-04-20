/**
 * Reusable Notification System for TMS Pro WebView screens.
 *
 * Usage:
 *   1. Add getNotificationCSS() inside <style> or <head> of your HTML string.
 *   2. Add getNotificationJS() at the bottom of your HTML <script>.
 *   3. Call JS helpers: showToast('msg', 'success'|'error'|'warning'|'info')
 *   4. Insert inline banners with: inlineBanner('msg', 'success'|'error'|'warning'|'info'|'dev')
 */

// ─── Shared CSS for all notification types ────────────────────────────────────
export const getNotificationCSS = () => `
  /* Toast container */
  #toast-root {
    position: fixed;
    top: 16px;
    left: 50%;
    transform: translateX(-50%);
    z-index: 9999;
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 8px;
    width: calc(100% - 32px);
    max-width: 400px;
    pointer-events: none;
  }
  .toast {
    display: flex;
    align-items: flex-start;
    gap: 12px;
    padding: 14px 16px;
    border-radius: 14px;
    box-shadow: 0 8px 32px rgba(0,0,0,0.18);
    backdrop-filter: blur(8px);
    pointer-events: all;
    animation: toastIn 0.35s cubic-bezier(0.34,1.56,0.64,1) forwards;
    width: 100%;
    font-family: Inter, sans-serif;
    font-size: 14px;
    font-weight: 500;
    line-height: 1.4;
    border-left: 4px solid transparent;
  }
  .toast.hiding { animation: toastOut 0.25s ease forwards; }
  .toast-success { background: #f0fdf4; border-color: #22c55e; color: #15803d; }
  .toast-error   { background: #fef2f2; border-color: #ef4444; color: #b91c1c; }
  .toast-warning { background: #fffbeb; border-color: #f59e0b; color: #92400e; }
  .toast-info    { background: #eff6ff; border-color: #3b82f6; color: #1e40af; }
  .toast-dev     { background: #f0fdf4; border-color: #10b981; color: #065f46; }
  .toast-icon { font-size: 22px; flex-shrink: 0; margin-top: 1px; }
  .toast-close {
    margin-left: auto; cursor: pointer; opacity: 0.5; font-size: 18px;
    background: none; border: none; color: inherit; padding: 0; line-height:1;
  }
  .toast-close:hover { opacity: 1; }
  
  /* Inline alert banners */
  .alert-banner {
    display: flex;
    gap: 10px;
    align-items: flex-start;
    padding: 12px 16px;
    border-radius: 12px;
    border-left: 4px solid transparent;
    font-family: Inter, sans-serif;
    font-size: 13px;
    font-weight: 500;
    line-height: 1.5;
    margin-bottom: 8px;
  }
  .alert-success { background: #f0fdf4; border-color: #22c55e; color: #15803d; }
  .alert-error   { background: #fef2f2; border-color: #ef4444; color: #b91c1c; }
  .alert-warning { background: #fffbeb; border-color: #f59e0b; color: #92400e; }
  .alert-info    { background: #eff6ff; border-color: #3b82f6; color: #1e40af; }
  .alert-dev     { background: #ecfdf5; border-color: #10b981; color: #065f46; font-family: monospace; }
  .alert-icon { font-size: 20px; flex-shrink: 0; }
  .alert-title { font-weight: 700; margin-bottom: 2px; }
  .alert-body  { opacity: 0.85; }

  @keyframes toastIn {
    from { opacity: 0; transform: translateY(-20px) scale(0.9); }
    to   { opacity: 1; transform: translateY(0) scale(1); }
  }
  @keyframes toastOut {
    from { opacity: 1; transform: translateY(0) scale(1); }
    to   { opacity: 0; transform: translateY(-16px) scale(0.95); }
  }
`;

// ─── JS Toast Engine (embed once per page) ────────────────────────────────────
export const getNotificationJS = () => `
  (function() {
    // Create toast root once
    if (!document.getElementById('toast-root')) {
      const root = document.createElement('div');
      root.id = 'toast-root';
      document.body.appendChild(root);
    }

    const ICONS = { success: 'check_circle', error: 'cancel', warning: 'warning', info: 'info', dev: 'bug_report' };

    window.showToast = function(message, type, title, duration) {
      type = type || 'info';
      duration = duration || 3500;
      const root = document.getElementById('toast-root');
      const t = document.createElement('div');
      t.className = 'toast toast-' + type;
      t.innerHTML =
        '<span class="material-symbols-outlined toast-icon">' + (ICONS[type] || 'info') + '</span>' +
        '<div style="flex:1">' +
          (title ? '<div style="font-weight:700;margin-bottom:2px">' + title + '</div>' : '') +
          '<div>' + message + '</div>' +
        '</div>' +
        '<button class="toast-close" onclick="this.parentElement.remove()">&#x2715;</button>';
      root.appendChild(t);
      setTimeout(function() {
        t.classList.add('hiding');
        setTimeout(function() { t.remove(); }, 260);
      }, duration);
    };

    // Shorthand helpers
    window.toastSuccess = function(msg, title) { window.showToast(msg, 'success', title); };
    window.toastError   = function(msg, title) { window.showToast(msg, 'error', title, 5000); };
    window.toastWarning = function(msg, title) { window.showToast(msg, 'warning', title); };
    window.toastInfo    = function(msg, title) { window.showToast(msg, 'info', title); };
    window.toastDev     = function(msg, title) { window.showToast(msg, 'dev', title || 'Dev', 8000); };
  })();
`;

// ─── Inline HTML Alert Banners (returned as HTML strings) ─────────────────────
const BANNER_ICONS: Record<string, string> = {
    success: 'check_circle',
    error: 'cancel',
    warning: 'warning',
    info: 'info',
    dev: 'bug_report',
};

type BannerType = 'success' | 'error' | 'warning' | 'info' | 'dev';

/**
 * Returns an inline HTML alert banner string to embed directly in HTML.
 * Example: inlineBanner('OTP: 123456', 'dev', 'Dev Info')
 */
export const inlineBanner = (
    message: string,
    type: BannerType = 'info',
    title?: string,
) => `
  <div class="alert-banner alert-${type}">
    <span class="material-symbols-outlined alert-icon">${BANNER_ICONS[type] || 'info'}</span>
    <div>
      ${title ? `<div class="alert-title">${title}</div>` : ''}
      <div class="alert-body">${message}</div>
    </div>
  </div>
`;

/**
 * Returns a full <head> snippet to inject: CSS + Google Fonts (Material Symbols).
 * Embed this inside the <head> of any HTML page.
 */
export const getNotificationHeadSnippet = () => `
  <link href="https://fonts.googleapis.com/css2?family=Material+Symbols+Outlined:wght,FILL@100..700,0..1&display=swap" rel="stylesheet"/>
  <style>${getNotificationCSS()}</style>
`;
