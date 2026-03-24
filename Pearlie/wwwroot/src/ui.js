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
      const provider = grouped[name];

      const card = document.createElement('div');
      card.className = 'provider-card';

      card.innerHTML = `
        <div class="provider-header">
          <h3>${name}</h3>
        </div>

        <div class="provider-meta">
          <div><strong>Specialty:</strong> ${provider.specialty || 'N/A'}</div>
          <div><strong>NPI:</strong> ${provider.npi || 'N/A'}</div>
          <div><strong>Type:</strong> ${provider.type || 'N/A'}</div>
        </div>

        <div class="address-list"></div>
      `;

      const addrContainer = card.querySelector('.address-list');

      provider.addresses.forEach(a => {
        const addr = document.createElement('div');
        addr.className = 'address-card';

        addr.innerHTML = `
          <div>${a.address}${a.address_2 ? `, ${a.address_2}` : ''}</div>
          <div>${a.city}, ${a.state} ${a.zip}</div>
          <div>${a.phone ? `<a href="tel:${a.phone}">${a.phone}</a>` : ''}</div>
        `;

        addrContainer.appendChild(addr);
      });

      this.paginatedList.appendChild(card);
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