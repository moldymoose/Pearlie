export class API {
  static async fetchProviders(query) {
    const response = await fetch('/api/providers/search', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({query})
    });

    return await response.json();
  }
}