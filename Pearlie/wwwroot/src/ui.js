export class UIManager {
  constructor() {
    this.bubble = document.getElementById('speechBubble');
    this.panel = document.getElementById('providerPanel');
    this.list = document.getElementById('providerList');
    this.paginatedList = document.getElementById('providersList');
    this.pagination = document.getElementById('pagination');
  }


  showPanel() {
    this.panel.style.display = 'block';
  }

  renderProviders(grouped, page, pageSize) {
    const names = Object.keys(grouped);

    const start = (page - 1) * pageSize;
    const pageNames = names.slice(start, start + pageSize);

    this.paginatedList.innerHTML = '';

    pageNames.forEach(name => {
      const li = document.createElement('li');
      li.innerHTML = `<strong>${name}</strong><br>${grouped[name].join('<br>')}`;
      this.paginatedList.appendChild(li);
    });

    this.renderPagination(names.length, page, pageSize);
  }

  renderPagination(totalItems, page, pageSize) {
    const totalPages = Math.ceil(totalItems / pageSize);

    this.pagination.innerHTML = '';

    if (totalPages <= 1) return;

    if (page > 1) {
      const prev = document.createElement('button');
      prev.textContent = 'Previous';
      prev.onclick = () => window.dispatchEvent(
        new CustomEvent('pageChange', { detail: page - 1 })
      );
      this.pagination.appendChild(prev);
    }

    const info = document.createElement('span');
    info.textContent = ` Page ${page} of ${totalPages} `;
    this.pagination.appendChild(info);

    if (page < totalPages) {
      const next = document.createElement('button');
      next.textContent = 'Next';
      next.onclick = () => window.dispatchEvent(
        new CustomEvent('pageChange', { detail: page + 1 })
      );
      this.pagination.appendChild(next);
    }
  }
}