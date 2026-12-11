// JavaScript for DataGrid.razor.
//
// Kept beside the component (the Blazor ".razor.js" collocated convention) so the script ships with the
// grid instead of having to be pasted into the app's host page. DataGrid.razor pulls this file in with
// its own <script type="module"> tag, so any page that renders a grid gets these functions automatically.

// Brings a grid's failure message into view after a failed save. Accepts the row-level message id
// first, then the grid-level fallback, so whichever is actually rendered wins.
window.scrollToGridMessage = function (primaryId, fallbackId) {
    const el = document.getElementById(primaryId)
        || (fallbackId ? document.getElementById(fallbackId) : null);
    if (!el) return;
    el.scrollIntoView({ block: 'nearest', behavior: 'smooth' });
};
