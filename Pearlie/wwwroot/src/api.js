export class API {
  static async fetchProviders(address) {
    const response = await fetch('/api/providers/search', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({address})
    });

    return await response.json();
  }
}