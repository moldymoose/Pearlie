export class API {
  static async fetchProviders(address, range) {
    const response = await fetch('/api/providers/search', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ address, range })
    });

    return await response.json();
  }
}