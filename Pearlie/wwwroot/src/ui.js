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

  renderProviders(addresses, page, pageSize) {
    const start = (page - 1) * pageSize;
    const pageItems = addresses.slice(start, start + pageSize);

    this.paginatedList.innerHTML = '';

    pageItems.forEach(item => {
      const card = document.createElement('div');
      card.className = 'address-card';

      card.innerHTML = `
        <div class="provider-header">
          <h3>${item.provider.name}</h3>
        </div>

        <div class="provider-meta">
          <div><strong>Specialty:</strong> ${item.provider.specialty || 'N/A'}</div>
          <div><strong>Distance:</strong> ${Math.round(item.distance)} miles</div>
        </div>

        <div class="address-details">
          <div>${item.address}${item.address_2 ? `, ${item.address_2}` : ''}</div>
          <div>${item.city}, ${item.state} ${item.zip}</div>
          <div>${item.phone ? `<a href="tel:${item.phone}">${item.phone}</a>` : ''}</div>
        </div>
      `;

      this.paginatedList.appendChild(card);
    });

    this.renderPagination(addresses.length, page, pageSize);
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

  hidePanel() {
    this.panel.style.display = 'none';
  }
}