const focusableSelector = [
  'a[href]',
  'button:not([disabled])',
  'input:not([disabled]):not([type="hidden"])',
  'select:not([disabled])',
  'textarea:not([disabled])',
  '[tabindex]:not([tabindex="-1"])'
].join(',');

let scrollLocks = 0;
let previousOverflow = '';

// Keeps keyboard focus inside a panel and stops the page behind it from scrolling, until release() is called.
export function trapFocus(panel) {
  const previouslyFocused = document.activeElement;
  const focusable = () =>
    [...panel.querySelectorAll(focusableSelector)].filter(element => element.getClientRects().length > 0);

  const onKeyDown = event => {
    if (event.key !== 'Tab') {
      return;
    }

    const elements = focusable();
    if (elements.length === 0) {
      event.preventDefault();
      panel.focus();
      return;
    }

    const first = elements[0];
    const last = elements[elements.length - 1];
    const active = document.activeElement;
    if (event.shiftKey && (active === first || active === panel)) {
      event.preventDefault();
      last.focus();
    } else if (!event.shiftKey && active === last) {
      event.preventDefault();
      first.focus();
    }
  };

  panel.addEventListener('keydown', onKeyDown);
  if (scrollLocks++ === 0) {
    previousOverflow = document.body.style.overflow;
    document.body.style.overflow = 'hidden';
  }

  if (!panel.contains(previouslyFocused)) {
    (panel.querySelector('[autofocus]') ?? panel).focus();
  }

  return {
    release() {
      panel.removeEventListener('keydown', onKeyDown);
      if (--scrollLocks === 0) {
        document.body.style.overflow = previousOverflow;
      }

      if (previouslyFocused?.isConnected) {
        previouslyFocused.focus();
      }
    }
  };
}

// Stops the browser's own action for some keys, such as scrolling the page with the arrows. Keys in
// `whenExpanded` are only stopped while the element has aria-expanded="true".
export function suppressKeys(element, always, whenExpanded) {
  element.addEventListener('keydown', event => {
    const isExpanded = element.getAttribute('aria-expanded') === 'true';
    if (always.includes(event.key) || (isExpanded && whenExpanded.includes(event.key))) {
      event.preventDefault();
    }
  });
}
